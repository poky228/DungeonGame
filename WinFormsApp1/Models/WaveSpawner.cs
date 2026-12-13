namespace DungeonGame.Models
{
    internal class WaveSpawner
    {
        public List<Enemy> CreateWave(int waveNumber)
        {
            var enemies = new List<Enemy>();
            enemies.Add(new Enemy(936, 10));
            enemies.Add(new Enemy(10, 516));
            if (waveNumber >= 2) enemies.Add(new Enemy(1862, 516, true));
            if (waveNumber >= 3) enemies.Add(new Enemy(936, 70, true));
            return enemies;
        }
    }
}
