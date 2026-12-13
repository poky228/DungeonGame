using DungeonGame.Models;

namespace DungeonGame.Controllers
{
    public class GameController
    {
        private readonly GameModel _model;
        private readonly HashSet<Keys> _pressedKeys = new HashSet<Keys>();
        private readonly System.Windows.Forms.Timer _gameTimer = new System.Windows.Forms.Timer { Interval = 16 };
        private readonly System.Diagnostics.Stopwatch _tickClock = System.Diagnostics.Stopwatch.StartNew();

        public GameController(GameModel model)
        {
            _model = model;
            _gameTimer.Tick += OnGameTick;
        }

        public void OnRestartRequested(object? sender, EventArgs e)
        {
            _model.RestartGame();
            _pressedKeys.Clear();
            _tickClock.Restart();
            _gameTimer.Start();
        }

        public void OnResumeRequested(object? sender, EventArgs e)
        {
            if (_model.IsPaused)
            {
                _model.SwitchPause();
            }
        }

        public void OnKeyDown(object? sender, KeyEventArgs eventArgs)
        {
            if (!_model.IsStarted) 
                return;
            _pressedKeys.Add(eventArgs.KeyCode);

            if (_model.IsGameOver || _model.IsVictory) 
                return;

                if (eventArgs.KeyCode == Keys.Escape) 
                { 
                    _model.SwitchPause(); 
                }
        }

        public void OnKeyUp(object? sender, KeyEventArgs eventArgs)
        {
            _pressedKeys.Remove(eventArgs.KeyCode);
        }

        private void OnGameTick(object? sender, EventArgs e)
        {
            var elapsedSeconds = (float)_tickClock.Elapsed.TotalSeconds;
            _tickClock.Restart();

            if (_model.IsPaused) return;

            UpdateHeroMovement();
            _model.UpdateGame(elapsedSeconds);

            if (_model.IsGameOver || _model.IsVictory)
            {
                _gameTimer.Stop();
            }
        }

        private void UpdateHeroMovement()
        {
            var deltaX = 0f;
            var deltaY = 0f;
            if (_pressedKeys.Contains(Keys.W)) { deltaY--; }
            if (_pressedKeys.Contains(Keys.S)) { deltaY++; }
            if (_pressedKeys.Contains(Keys.A)) { deltaX--; }
            if (_pressedKeys.Contains(Keys.D)) { deltaX++; }
            var length = MathF.Sqrt(deltaX * deltaX + deltaY * deltaY);
            if (length > 0)
            {
                _model.TryMoveHero(
                    deltaX / length * 10,
                    deltaY / length * 10
                );
            }
        }
    }
}
