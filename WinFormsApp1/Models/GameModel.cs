using System.Xml.Serialization;

namespace DungeonGame.Models
{
    public class GameModel
    {
        public bool IsPaused { get; private set; }
        public bool IsStarted { get; private set; } = false;
        public int CurrentWave { get; private set; } 
        public bool IsGameOver => Hero.Health <= 0;
        public bool IsVictory => CurrentWave == 3 && Enemies.Count == 0 && !IsGameOver;
        public Player Hero { get; private set; } = new Player { };
        public List<Enemy> Enemies { get; } = new List<Enemy>();
        public List<HealthPotion> HealthPotions { get; } = new List<HealthPotion>();
        public List<AttackSpeedPickup> AttackSpeedPickups { get; } = new List<AttackSpeedPickup>();
        private readonly WaveSpawner _waveSpawner = new WaveSpawner();
        public float WaveDelayRemaining { get; private set; }
        public bool IsBetweenWaves => WaveDelayRemaining > 0;
        public const float SwordOffset = 32f;
        public const float SwordLength = 75f;
        public float SwordAngle { get; private set; }
        public float SwordRotationSpeed = 8f;
        private readonly HashSet<Enemy> _enemiesTouchingSword = new HashSet<Enemy>();
        public List<(float X, float Y, bool OnHero, int Age)> Splashes { get; } = new List<(float X, float Y, bool OnHero, int Age)>();

        public event EventHandler? GameStarted;
        public event EventHandler? PauseChanged;
        public event EventHandler? GameFinished;
        public event EventHandler? GameStateChanged;

        public void RestartGame()
        {
            Hero = new Player { };
            Splashes.Clear();
            Enemies.Clear();
            HealthPotions.Clear();
            AttackSpeedPickups.Clear();
            _enemiesTouchingSword.Clear();
            SwordRotationSpeed = 8f;
            CurrentWave = 1;
            WaveDelayRemaining = 0;
            Enemies.AddRange(_waveSpawner.CreateWave(CurrentWave));
            IsPaused = false;
            IsStarted = true;
            GameStarted?.Invoke(this, EventArgs.Empty);
        }

        public void UpdateGame(float elapsedSeconds) 
        {
            if (IsPaused || IsGameOver || IsVictory)
                return;
            UpdateWaveDelay(elapsedSeconds);
            UpdateSplashes();
            RotateSword(SwordRotationSpeed);
            TryCollectHealthPotion();
            TryCollectAttackSpeedPickup();
            MoveEnemiesTowardsHero();
            UpdateCombat();
            GameStateChanged?.Invoke(this, EventArgs.Empty);
        }

        public void SwitchPause()
        {
            IsPaused = !IsPaused;
            PauseChanged?.Invoke(this, EventArgs.Empty);
        }

        public void UpdateCombat()
        {
            if (IsPaused || IsGameOver || IsVictory)
                return;
            UpdateSwordHits();
            UpdateEnemyBites();
            if (IsGameOver || IsVictory)
                GameFinished?.Invoke(this, EventArgs.Empty);
        }

        public void MoveEnemiesTowardsHero()
        {
            if (IsPaused)
            {
                return;
            }
            foreach (var enemy in Enemies)
            {
                var deltaX = Hero.CenterX - enemy.CenterX;
                var deltaY = Hero.CenterY - enemy.CenterY;

                var distance = MathF.Sqrt(deltaX * deltaX + deltaY * deltaY);

                if (distance > 0)
                {
                    var step = MathF.Min(enemy.Speed, distance);
                    var moveX = deltaX / distance * step;
                    var moveY = deltaY / distance * step;

                    if (CanEnemyMoveTo(enemy, moveX, 0))
                        enemy.Move(moveX, 0);

                    if (CanEnemyMoveTo(enemy, 0, moveY))
                        enemy.Move(0, moveY);
                }
            }
        }

        private bool CanEnemyMoveTo(Enemy enemy, float deltaX, float deltaY)
        {
            var nextBounds = new RectangleF(
                enemy.X + deltaX, enemy.Y + deltaY,
                enemy.Width, enemy.Height);

            if (nextBounds.IntersectsWith(Hero.Bounds))
                return false;

            foreach (var other in Enemies)
            {
                if (other == enemy)
                    continue;

                if (nextBounds.IntersectsWith(other.Bounds))
                    return false;
            }

            return true;
        }

        public void TryMoveHero(float deltaX, float deltaY)
        {
            bool IsFree(float x, float y)
            { 
                if (x < 10 || y < 10 || x + Hero.Width > 1910 || y + Hero.Height > 1070)
                    return false;

                var nextHeroBounds = new RectangleF(x, y, Hero.Width, Hero.Height);
                foreach (var enemy in Enemies)
                {
                    if (nextHeroBounds.IntersectsWith(enemy.Bounds))
                        return false;
                }

                return true;
            }

            if (IsFree(Hero.X + deltaX, Hero.Y))
                Hero.Move(deltaX, 0);

            if (IsFree(Hero.X, Hero.Y + deltaY))
                Hero.Move(0, deltaY);
        }

        public void UpdateEnemyBites()
        {
            if (IsPaused)
                return;
            var biteZone = Hero.Bounds;
            biteZone.Inflate(6f, 6f);
            foreach(var enemy in Enemies)
            {
                enemy.TickBiteCooldown();
                if (biteZone.IntersectsWith(enemy.Bounds) && enemy.BiteCooldown == 0)
                {
                    Hero.TakeDamage(enemy.Damage);
                    Splashes.Add((Hero.CenterX, Hero.CenterY, true, 0));
                    enemy.StartBiteCooldown();
                }
            }
        }

        private void RemoveDeadEnemies()
        {
            foreach (var enemy in Enemies)
            {
                if (enemy.Health > 0)
                    continue;

                if (enemy.IsHeavy)
                {
                    AttackSpeedPickups.Add(new AttackSpeedPickup(enemy.CenterX, enemy.CenterY));
                }
                else
                {
                    HealthPotions.Add(new HealthPotion(enemy.CenterX, enemy.CenterY));
                }
            }

            _enemiesTouchingSword.RemoveWhere(enemy => enemy.Health <= 0);
            Enemies.RemoveAll(enemy => enemy.Health <= 0);
        }

        public void RotateSword(float angleStep)
        {
            SwordAngle = (SwordAngle + angleStep) % 360f;
        }

        public void IncreaseSwordSpeed()
        {
            SwordRotationSpeed += 4f;
        }

        private PointF GetSwordPoint(float distance)
        {
            var radians = SwordAngle * (float)Math.PI / 180f;
            return new PointF(
                Hero.CenterX + MathF.Cos(radians) * distance,
                Hero.CenterY + MathF.Sin(radians) * distance
            );
        }

        private bool IsSwordHittingEnemy(Enemy enemy)
        {
            if (IsPaused)
                return false;
            for (float distance = SwordOffset + 4f; distance <= SwordOffset + SwordLength; distance += 2f)
            {
                var swordPoint = GetSwordPoint(distance);
                if (enemy.Bounds.Contains(swordPoint))
                    return true;
            }
            return false;
        }

        public void UpdateSwordHits()
        {
            if (IsPaused)
                return;
            foreach (var enemy in Enemies)
            {
                bool isHitting = IsSwordHittingEnemy(enemy);
                if (isHitting && !_enemiesTouchingSword.Contains(enemy))
                {
                    enemy.TakeDamage(Hero.Damage);
                    Splashes.Add((enemy.CenterX, enemy.CenterY, false, 0));
                    _enemiesTouchingSword.Add(enemy);
                }
                else if (!isHitting && _enemiesTouchingSword.Contains(enemy))
                {
                    _enemiesTouchingSword.Remove(enemy);
                }
            }
            RemoveDeadEnemies();

            if (Enemies.Count == 0 && CurrentWave < 3 && !IsBetweenWaves)
            {
                WaveDelayRemaining = 5f;
            } 
        }

        public void UpdateWaveDelay(float elapsedSeconds)
        {
            if (IsPaused || !IsBetweenWaves) return;
            WaveDelayRemaining = Math.Max(0f, WaveDelayRemaining - elapsedSeconds);
            if (WaveDelayRemaining == 0f && CurrentWave < 3)
            {
                CurrentWave++;
                Enemies.AddRange(_waveSpawner.CreateWave(CurrentWave));
            }
        }

        public void UpdateSplashes()
        {
            for (int i = Splashes.Count - 1; i >= 0; i--)
            {
                var (x, y, onHero, age) = Splashes[i];
                age++;
                if (age > 12) // Remove splash after 12 ticks
                {
                    Splashes.RemoveAt(i);
                }
                else
                {
                    Splashes[i] = (x, y, onHero, age);
                }
            }
        }

        public void TryCollectHealthPotion()
        {
            if (Hero.Health >= 100) return;
            for (int i = HealthPotions.Count - 1; i >= 0; i--)
            {
                var potion = HealthPotions[i];
                if (Hero.Bounds.Contains(potion.X, potion.Y))
                {
                    Hero.Heal(potion.HealAmount);
                    HealthPotions.RemoveAt(i);
                    return;
                }
            }
        }

        public void TryCollectAttackSpeedPickup()
        {
            for (int i = AttackSpeedPickups.Count - 1; i >= 0; i--)
            {
                var pickup = AttackSpeedPickups[i];
                if (Hero.Bounds.Contains(pickup.X, pickup.Y))
                {
                    IncreaseSwordSpeed();
                    AttackSpeedPickups.RemoveAt(i);
                    return;
                }
            }
        }
    }
}
