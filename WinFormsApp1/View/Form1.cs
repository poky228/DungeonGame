using DungeonGame.Models;

namespace DungeonGame
{
    public partial class Form1 : Form
    {
        private readonly Panel _pausePanel;
        private readonly Button _resumeButton;
        private readonly Label _winOrLoseLabel;
        private readonly Panel _startPanel;
        private readonly GameModel _model;
        private readonly Font _heroHpFont = new Font("Arial", 16, FontStyle.Bold);
        private readonly Image _heroImage = Image.FromFile(Path.Combine(AppContext.BaseDirectory, "Assets", "hero.png"));
        private readonly Image _enemyImage = Image.FromFile(Path.Combine(AppContext.BaseDirectory, "Assets", "monster-blue.png"));
        private readonly Image _heavyEnemyImage = Image.FromFile(Path.Combine(AppContext.BaseDirectory, "Assets", "monster-heavy.png"));
        private readonly Image _swordImage = Image.FromFile(Path.Combine(AppContext.BaseDirectory, "Assets", "sword.png"));
        private readonly Image _dungeonFloorImage = Image.FromFile(Path.Combine(AppContext.BaseDirectory, "Assets", "dungeon.png"));
        private readonly Image _menuBackgroundImage = Image.FromFile(Path.Combine(AppContext.BaseDirectory, "Assets", "menu-background.png"));
        private readonly Image _defeatBackgroundImage = Image.FromFile(Path.Combine(AppContext.BaseDirectory, "Assets", "defeat.png"));
        private readonly Image _victoryBackgroundImage = Image.FromFile(Path.Combine(AppContext.BaseDirectory, "Assets", "victory.png"));

        public Form1(GameModel model)
        {
            _model = model;

            InitializeComponent();
            DoubleBuffered = true;
            Text = "На дне подзмелья";
            FormBorderStyle = FormBorderStyle.None;
            WindowState = FormWindowState.Maximized;
            BackColor = Color.Black;
            KeyPreview = true;
            
            _pausePanel = new Panel();
            _pausePanel.Size = new Size(400, 300);
            _pausePanel.BackColor = Color.DimGray;
            _pausePanel.Visible = false;
            Controls.Add(_pausePanel);

            _winOrLoseLabel = new Label();
            _winOrLoseLabel.ForeColor = Color.White;
            _winOrLoseLabel.Font = new Font("Arial", 24, FontStyle.Bold);
            _winOrLoseLabel.Size = new Size(400, 50);
            _winOrLoseLabel.Location = new Point(0, 20);
            _winOrLoseLabel.TextAlign = ContentAlignment.MiddleCenter;
            _pausePanel.Controls.Add(_winOrLoseLabel);

            _resumeButton = new Button { Text = "Продолжить" };
            _resumeButton.Size = new Size(200, 50);
            _resumeButton.Location = new Point((_pausePanel.ClientSize.Width - _resumeButton.Width) / 2, (_pausePanel.ClientSize.Height - (_resumeButton.Height * 3 + 40)) / 2);
            _resumeButton.BackColor = Color.White;
            _resumeButton.ForeColor = Color.Black;
            _pausePanel.Controls.Add(_resumeButton);
            _resumeButton.Click += (sender, e) => ResumeRequested?.Invoke(this, EventArgs.Empty);

            var restartButton = new Button();
            restartButton.Text = "Начать заново";
            restartButton.Size = new Size(200, 50);
            restartButton.Location = new Point((_pausePanel.ClientSize.Width - restartButton.Width) / 2, _resumeButton.Bottom + 20);
            restartButton.BackColor = Color.White;
            restartButton.ForeColor = Color.Black;
            _pausePanel.Controls.Add(restartButton);
            restartButton.Click += (sender, e) => RestartRequested?.Invoke(this, EventArgs.Empty);

            var exitButton = new Button();
            exitButton.Text = "Выйти";
            exitButton.Size = new Size(200, 50);
            exitButton.Location = new Point((_pausePanel.ClientSize.Width - exitButton.Width) / 2, restartButton.Bottom + 20);
            exitButton.BackColor = Color.White;
            exitButton.ForeColor = Color.Black;
            _pausePanel.Controls.Add(exitButton);
            exitButton.Click += (sender, e) => ExitRequested?.Invoke(this, EventArgs.Empty);

            _startPanel = new Panel();
            _startPanel.Dock = DockStyle.Fill;
            _startPanel.BackgroundImage = _menuBackgroundImage;
            _startPanel.BackgroundImageLayout = ImageLayout.Stretch;
            Controls.Add(_startPanel);
            _startPanel.BringToFront();

            var startButton = new Button();
            startButton.Text = "Начать игру";
            startButton.Size = new Size(240, 55);
            startButton.Font = new Font("Arial", 18, FontStyle.Bold);
            startButton.ForeColor = Color.White;
            startButton.BackColor = Color.FromArgb(35, 45, 40);
            _startPanel.Controls.Add(startButton);

            var menuExitButton = new Button();
            menuExitButton.Text = "Выйти";
            menuExitButton.Size = new Size(240, 55);
            menuExitButton.Font = new Font("Arial", 18, FontStyle.Bold);
            menuExitButton.ForeColor = Color.White;
            menuExitButton.BackColor = Color.FromArgb(35, 45, 40);
            _startPanel.Controls.Add(menuExitButton);

            void PositionMenuButtons()
            {
                startButton.Location = new Point(
                    (_startPanel.ClientSize.Width - startButton.Width) / 2,
                    _startPanel.ClientSize.Height / 2
                );

                menuExitButton.Location = new Point(
                    startButton.Left,
                    startButton.Bottom + 20
                );
            }

            _startPanel.Resize += (sender, e) => PositionMenuButtons();
            PositionMenuButtons();

            menuExitButton.Click += (sender, e) => ExitRequested?.Invoke(this, EventArgs.Empty);

            startButton.Click += (sender, e) => StartRequested?.Invoke(this, EventArgs.Empty);

            _model.GameStarted += OnGameStarted;
            _model.PauseChanged += OnPauseChanged;
            _model.GameFinished += OnGameFinished;
            _model.GameStateChanged += (sender, e) => Invalidate();
        }

        private void OnGameStarted(object? sender, EventArgs e)
        {
            HideStartMenu();
            ShowPauseMenu(false);
            Invalidate();
        }

        private void OnPauseChanged(object? sender, EventArgs e)
        {
            ShowPauseMenu(_model.IsPaused);
            Invalidate();
        }

        private void OnGameFinished(object? sender, EventArgs e)
        {
            ShowPauseMenu(true);
            Invalidate();
        }


        public event EventHandler? ResumeRequested;
        public event EventHandler? RestartRequested;
        public event EventHandler? ExitRequested;
        public event EventHandler? StartRequested;

        public void HideStartMenu()
        {
            _startPanel.Visible = false;
            Focus();
        }
        public void ShowPauseMenu(bool IsPaused)
        {
            var X = (ClientSize.Width - _pausePanel.Width) / 2;
            var Y = (ClientSize.Height - _pausePanel.Height) / 2;
            _pausePanel.Location = new Point(X, Y);
            _resumeButton.Visible = !_model.IsGameOver && !_model.IsVictory;
            if (_model.IsGameOver)
            {
                _winOrLoseLabel.ForeColor = Color.Red;
                _winOrLoseLabel.Text = "Поражение!";
            }
            else if (_model.IsVictory)
            {
                _winOrLoseLabel.ForeColor = Color.Green;
                _winOrLoseLabel.Text = "Победа!";
            }
            else _winOrLoseLabel.Text = "";
            _winOrLoseLabel.Visible = _model.IsGameOver || _model.IsVictory;
            _pausePanel.BackColor = (_model.IsGameOver || _model.IsVictory) ? Color.Transparent : Color.DimGray;
            _pausePanel.Visible = IsPaused;
        }
        
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.NearestNeighbor;

            DrawBackgroundImage(e);
            if (_model.IsGameOver || _model.IsVictory)
                return;
            DrawItems(e);
            DrawHero(e);
            DrawSword(e);
            DrawEnemies(e);
            DrawHeroHealth(e);
            DrawSplashes(e);
            DrawWaveCountdown(e);
        }

        private void DrawBackgroundImage(PaintEventArgs e)
        {
            if (_model.IsGameOver)
            {
                e.Graphics.DrawImage(_defeatBackgroundImage, 0, 0, ClientSize.Width, ClientSize.Height);
                return;
            }
            else if (_model.IsVictory)
            {
                e.Graphics.DrawImage(_victoryBackgroundImage, 0, 0, ClientSize.Width, ClientSize.Height);
                return;
            }
            else
            {
                e.Graphics.DrawImage(_dungeonFloorImage, 0, 0, ClientSize.Width, ClientSize.Height);
            }
        }

        private void DrawItems(PaintEventArgs e)
        {
            foreach (var potion in _model.HealthPotions)
            {
                e.Graphics.FillEllipse(Brushes.LimeGreen, potion.X - 8, potion.Y - 8, 16, 16);
                e.Graphics.FillRectangle(Brushes.SaddleBrown, potion.X - 3, potion.Y - 11, 6, 4);
            }
            foreach (var pickup in _model.AttackSpeedPickups)
            {
                e.Graphics.FillPolygon(Brushes.DeepSkyBlue, new PointF[]
                {
                    new PointF(pickup.X, pickup.Y - 10),
                    new PointF(pickup.X + 7, pickup.Y),
                    new PointF(pickup.X, pickup.Y + 10),
                    new PointF(pickup.X - 7, pickup.Y)
                });
            }
        }

        private void DrawHero(PaintEventArgs e)
        {
            e.Graphics.DrawImage(_heroImage, _model.Hero.X, _model.Hero.Y, _model.Hero.Width, _model.Hero.Height);
        }

        private void DrawSword(PaintEventArgs e)
        {
            var state = e.Graphics.Save();
            e.Graphics.TranslateTransform(_model.Hero.X + _model.Hero.Width / 2f, _model.Hero.Y + _model.Hero.Height / 2f);
            e.Graphics.RotateTransform(_model.SwordAngle);
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            e.Graphics.DrawImage(_swordImage, GameModel.SwordOffset, -8f, GameModel.SwordLength, 16f);
            e.Graphics.Restore(state);
        }

        private void DrawEnemies(PaintEventArgs e)
        {
            foreach (var enemy in _model.Enemies)
            {
                var enemyImage = enemy.IsHeavy ? _heavyEnemyImage : _enemyImage;
                e.Graphics.DrawImage(enemyImage, enemy.X, enemy.Y, enemy.Width, enemy.Height);
                e.Graphics.DrawString($"HP {enemy.Health}", new Font("Arial", 12), Brushes.Red, enemy.X, enemy.Y - Font.Height);
            }
        }

        private void DrawHeroHealth(PaintEventArgs e)
        {
            var hpText = $"HP {_model.Hero.Health}";
            var textSize = e.Graphics.MeasureString(hpText, _heroHpFont);
            var textX = _model.Hero.X + (_model.Hero.Width - textSize.Width) / 2f;
            var textY = Math.Max(1f, _model.Hero.Y - textSize.Height - 4f);
            for (int dx = -1; dx <= 1; dx++)
            {
                for (int dy = -1; dy <= 1; dy++)
                {
                    if (dx == 0 && dy == 0) continue;

                    e.Graphics.DrawString(hpText, _heroHpFont, Brushes.Black, textX + dx, textY + dy);
                }
            }
            e.Graphics.DrawString(hpText, _heroHpFont, Brushes.LimeGreen, textX, textY);
        }

        private void DrawSplashes(PaintEventArgs e)
        {
            foreach (var (x, y, onHero, age) in _model.Splashes)
            {
                var brush = onHero ? Brushes.Crimson : Brushes.GreenYellow;
                var spread = 4 + age * 2;
                e.Graphics.FillRectangle(brush, x - spread, y - spread, 4, 4);
                e.Graphics.FillRectangle(brush, x + spread, y - spread, 4, 4);
                e.Graphics.FillRectangle(brush, x - spread, y + spread, 4, 4);
                e.Graphics.FillRectangle(brush, x + spread, y + spread, 4, 4);
            }
        }

        private void DrawWaveCountdown(PaintEventArgs e)
        {
            if (_model.IsBetweenWaves)
            {
                var secondsLeft = (int)Math.Ceiling(_model.WaveDelayRemaining);
                var waveText = $"Волна {_model.CurrentWave + 1} начнется через {secondsLeft} секунд";
                var waveTextSize = e.Graphics.MeasureString(waveText, _heroHpFont);
                var waveTextX = (ClientSize.Width - waveTextSize.Width) / 2f;
                e.Graphics.DrawString(waveText, _heroHpFont, Brushes.Black, waveTextX + 1, 21f);
                e.Graphics.DrawString(waveText, _heroHpFont, Brushes.Red, waveTextX, 20f);
            }
        }
    }
}
