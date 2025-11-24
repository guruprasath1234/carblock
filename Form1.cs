using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace CarGame
{
    public partial class Form1 : Form
    {
        // ----- Game constants -----
        private readonly int playWidth = 520;
        private readonly int playHeight = 720;
        private readonly int laneCount = 3;
        private readonly int baseSpeed = 8;        // baseline road scroll speed
        private readonly int nitroBonus = 10;      // extra speed when nitro active
        private readonly string highScoreFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "highscore.txt");

        // ----- Dynamic game state -----
        private int score = 0;
        private int level = 1;
        private int highScore = 0;
        private int nitroCharge = 100; // 0..100
        private bool nitroActive = false;

        private int currentSpeed;
        private readonly Random rng = new Random();

        // Player (car)
        private readonly int carW = 52;
        private readonly int carH = 92;
        private float playerX; // float for smooth lane tween
        private readonly float playerY;

        // lanes
        private int laneWidth;
        private float[] laneCenters;

        // enemies
        private class Enemy { public float X; public float Y; public int W; public int H; public int Lane; }
        private readonly List<Enemy> enemies = new List<Enemy>();
        private int spawnCounter = 0;
        private int spawnInterval = 90;

        // road animation (moving stripes)
        private int stripeOffset = 0;
        private readonly int stripeHeight = 40;
        private readonly int stripeSpacing = 60;

        // explosion animation
        private bool exploding = false;
        private int explosionTick = 0;
        private readonly int explosionDuration = 24;

        // UI / timers
        private System.Windows.Forms.Timer gameTimer;

        // game states
        private enum GameState { Menu, Playing, Paused, GameOver }
        private GameState state = GameState.Menu;

        public Form1()
        {
            InitializeComponent();

                this.KeyPreview = true;         // allow form to receive key events
    this.KeyDown += Form1_KeyDown;

            // UI sizes
            panelRoad.Width = playWidth;
            panelRoad.Height = playHeight;

            this.ClientSize = new Size(770, 750);
            this.Text = "Car Racer - Modern UI";
            this.BackColor = Color.FromArgb(20, 20, 20);
            this.KeyPreview = true;
            this.KeyDown += Form1_KeyDown;

            // compute lane info
            laneWidth = playWidth / laneCount;
            laneCenters = new float[laneCount];
            for (int i = 0; i < laneCount; i++)
                laneCenters[i] = i * laneWidth + laneWidth / 2f - carW / 2f;

            // player start center lane
            int startLane = laneCount / 2;
            playerX = laneCenters[startLane];
            playerY = playHeight - carH - 16;

            // load high score
            highScore = LoadHighScore();
            lblHighScore.Text = $"High Score: {highScore}";

            // prepare timer
            gameTimer = new System.Windows.Forms.Timer();
            gameTimer.Interval = 16; // ~60 FPS
            gameTimer.Tick += GameTimer_Tick;

            UpdateUIState(); // set buttons initial
        }

        // ---------- UI button handlers ----------
        private void btnStart_Click(object? sender, EventArgs e)
        {
            if (state == GameState.Menu || state == GameState.GameOver)
                StartNewGame();
        }

        private void btnPause_Click(object? sender, EventArgs e)
        {
            if (state == GameState.Playing)
                PauseGame();
            else if (state == GameState.Paused)
                ResumeGame();
        }

        private void btnRestart_Click(object? sender, EventArgs e)
        {
            StartNewGame();
        }

        // ---------- Game lifecycle ----------
        private void StartNewGame()
        {
            // reset
            score = 0;
            level = 1;
            nitroCharge = 100;
            nitroActive = false;
            exploding = false;
            explosionTick = 0;
            spawnInterval = 90;
            currentSpeed = baseSpeed;

            enemies.Clear();
            spawnCounter = 0;

            // position player center lane
            playerX = laneCenters[laneCount / 2];

            state = GameState.Playing;
            gameTimer.Start();
            UpdateUIState();
            panelRoad.Invalidate();
        }

        private void PauseGame()
        {
            state = GameState.Paused;
            gameTimer.Stop();
            UpdateUIState();
            panelRoad.Invalidate();
        }

        private void ResumeGame()
        {
            state = GameState.Playing;
            gameTimer.Start();
            UpdateUIState();
        }

        private void EndGame()
        {
            state = GameState.GameOver;
            gameTimer.Stop();
            // explosion stays visible for a moment (if any)
            SaveHighScoreIfNeeded();
            UpdateUIState();
            panelRoad.Invalidate();
        }

        // ---------- Timer tick ----------
        private void GameTimer_Tick(object? sender, EventArgs e)
        {
            if (state != GameState.Playing) return;

            // road movement
            stripeOffset += currentSpeed;
            if (stripeOffset >= stripeSpacing) stripeOffset -= stripeSpacing;

            // spawn enemies occasionally
            spawnCounter++;
            if (spawnCounter >= spawnInterval)
            {
                spawnCounter = 0;
                SpawnEnemy();
            }

            // move enemies
            int effectiveSpeed = currentSpeed + (nitroActive ? nitroBonus : 0);
            for (int i = enemies.Count - 1; i >= 0; i--)
            {
                enemies[i].Y += effectiveSpeed;
                if (enemies[i].Y > playHeight + 200) enemies.RemoveAt(i);
            }

            // check collisions
            RectangleF playerRect = new RectangleF(playerX, playerY, carW, carH);
            foreach (var en in enemies)
            {
                var r = new RectangleF(en.X, en.Y, en.W, en.H);
                if (r.IntersectsWith(playerRect))
                {
                    // trigger explosion
                    exploding = true;
                    explosionTick = 0;
                    EndGame();
                    return;
                }
            }

            // nitro handling
            if (nitroActive)
            {
                nitroCharge = Math.Max(0, nitroCharge - 2);
                if (nitroCharge == 0) nitroActive = false;
            }
            else
            {
                nitroCharge = Math.Min(100, nitroCharge + 1);
            }
            progressNitro.Value = nitroCharge;

            // scoring & leveling (increase difficulty)
            score += 1;
            if (score % 800 == 0)
            {
                level++;
                currentSpeed = Math.Min(24, currentSpeed + 1);
                spawnInterval = Math.Max(35, spawnInterval - 6);
            }

            lblScore.Text = $"Score: {score}";
            lblLevel.Text = $"Level: {level}";

            // explosion animation tick if any
            if (exploding)
            {
                explosionTick++;
                if (explosionTick > explosionDuration) exploding = false;
            }

            panelRoad.Invalidate();
        }

        private void SpawnEnemy()
        {
            int lane = rng.Next(0, laneCount);
            float ex = laneCenters[lane];
            float ey = - (rng.Next(120, 400));
            enemies.Add(new Enemy { X = ex, Y = ey, W = carW, H = carH, Lane = lane });
        }

        // ---------- Input ----------
        private void Form1_KeyDown(object? sender, KeyEventArgs e)
        {
            if (state == GameState.Menu)
            {
                if (e.KeyCode == Keys.Enter) StartNewGame();
                return;
            }

            if (state == GameState.Playing)
            {
                if (e.KeyCode == Keys.Left) MovePlayerLeft();
                else if (e.KeyCode == Keys.Right) MovePlayerRight();
                else if (e.KeyCode == Keys.N) ToggleNitro();
                else if (e.KeyCode == Keys.P) PauseGame();
            }
            else if (state == GameState.Paused)
            {
                if (e.KeyCode == Keys.P) ResumeGame();
            }

            if (state == GameState.GameOver)
            {
                if (e.KeyCode == Keys.R) StartNewGame();
            }
        }

        private void MovePlayerLeft()
        {
            int curLane = GetPlayerLane();
            int newLane = Math.Max(0, curLane - 1);
            playerX = laneCenters[newLane];
        }

        private void MovePlayerRight()
        {
            int curLane = GetPlayerLane();
            int newLane = Math.Min(laneCount - 1, curLane + 1);
            playerX = laneCenters[newLane];
        }

        private int GetPlayerLane()
        {
            // find nearest lane center
            float best = float.MaxValue;
            int idx = 0;
            for (int i = 0; i < laneCount; i++)
            {
                var d = Math.Abs(playerX - laneCenters[i]);
                if (d < best) { best = d; idx = i; }
            }
            return idx;
        }

        private void ToggleNitro()
        {
            if (nitroActive) nitroActive = false;
            else if (nitroCharge > 10) nitroActive = true;
        }

        // ---------- Rendering ----------
        private void panelRoad_Paint(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            // draw background (sky/grass area)
            g.Clear(Color.FromArgb(28, 28, 30));

            // road rectangle
            int margin = 30;
            Rectangle roadRect = new Rectangle(margin, 0, playWidth - margin * 2, playHeight);
            using (Brush roadBrush = new SolidBrush(Color.FromArgb(40, 40, 40)))
                g.FillRectangle(roadBrush, roadRect);

            // draw lane separators and stripes (moving)
            int innerLeft = roadRect.Left;
            int innerW = roadRect.Width;
            int laneW = innerW / laneCount;

            using (Pen dashed = new Pen(Color.FromArgb(200, 220, 220, 220), 6))
            {
                dashed.DashStyle = System.Drawing.Drawing2D.DashStyle.Dash;
                for (int i = 1; i < laneCount; i++)
                {
                    int x = innerLeft + i * laneW;
                    g.DrawLine(dashed, x, 0, x, playHeight);
                }
            }

            // center stripes (moving)
            for (int i = -1; i < playHeight / stripeSpacing + 3; i++)
            {
                int y = i * stripeSpacing + (stripeOffset % stripeSpacing);
                Rectangle stripe = new Rectangle(roadRect.Left + innerW / 2 - 6, y, 12, stripeHeight);
                using (Brush sb = new SolidBrush(Color.FromArgb(210, 210, 210)))
                    g.FillRectangle(sb, stripe);
            }

            // draw enemies
            foreach (var en in enemies)
            {
                RectangleF er = new RectangleF(en.X + innerLeft, en.Y, en.W, en.H);
                DrawEnemy(g, er);
            }

            // draw player
            RectangleF pr = new RectangleF(playerX + innerLeft, playerY, carW, carH);
            DrawPlayer(g, pr);

            // explosion overlay if exploding (draw centered at player)
            if (exploding)
            {
                float t = explosionTick / (float)explosionDuration;
                float maxRadius = 120f;
                float radius = 20 + t * maxRadius;
                var center = new PointF(pr.X + pr.Width / 2, pr.Y + pr.Height / 2);
                using (Brush bx = new SolidBrush(Color.FromArgb((int)(200 * (1 - t)), 255, 160, 0)))
                    g.FillEllipse(bx, center.X - radius / 2, center.Y - radius / 2, radius, radius);
            }

            // draw UI overlay text when in Menu or GameOver
            if (state == GameState.Menu)
            {
                DrawBigOverlay(g, "CAR RACER", "Press 'Start Game' or Enter to begin");
            }
            else if (state == GameState.Paused)
            {
                DrawBigOverlay(g, "PAUSED", "Press P to resume");
            }
            else if (state == GameState.GameOver)
            {
                DrawBigOverlay(g, "GAME OVER", $"Score: {score}\nPress Restart or R");
            }
        }

        private void DrawPlayer(Graphics g, RectangleF r)
        {
            // main car body with gradient
            using (Brush body = new System.Drawing.Drawing2D.LinearGradientBrush(r, Color.FromArgb(20, 130, 220), Color.FromArgb(10, 80, 160), System.Drawing.Drawing2D.LinearGradientMode.Vertical))
            {
                g.FillRoundedRectangle(body, r, 10);
            }
            // window
            var win = new RectangleF(r.X + r.Width * 0.18f, r.Y + r.Height * 0.12f, r.Width * 0.64f, r.Height * 0.26f);
            using (Brush wb = new SolidBrush(Color.FromArgb(200, Color.LightSkyBlue)))
                g.FillRoundedRectangle(wb, win, 6);

            // wheels
            using (Brush wheel = new SolidBrush(Color.FromArgb(30, 30, 30)))
            {
                g.FillEllipse(wheel, r.X + 6, r.Y + r.Height - 12, 12, 12);
                g.FillEllipse(wheel, r.X + r.Width - 18, r.Y + r.Height - 12, 12, 12);
            }
        }

        private void DrawEnemy(Graphics g, RectangleF r)
        {
            using (Brush b = new SolidBrush(Color.FromArgb(200, 80, 80)))
                g.FillRoundedRectangle(b, r, 8);
            using (Pen p = new Pen(Color.FromArgb(40, 40, 40), 2))
                g.DrawRoundedRectangle(p, r, 8);

            // small highlight
            using (Brush h = new SolidBrush(Color.FromArgb(100, Color.White)))
                g.FillRectangle(h, r.X + 6, r.Y + 8, r.Width - 12, r.Height * 0.18f);
        }

        private void DrawBigOverlay(Graphics g, string title, string subtitle)
        {
            // translucent dark box
            RectangleF box = new RectangleF(60, playHeight / 2f - 120, playWidth - 120, 220);
            using (Brush back = new SolidBrush(Color.FromArgb(180, 10, 10, 10)))
                g.FillRoundedRectangle(back, box, 12);

            using (Font fTitle = new Font("Segoe UI", 28, FontStyle.Bold))
            using (Font fSub = new Font("Segoe UI", 12, FontStyle.Regular))
            using (Brush fb = new SolidBrush(Color.White))
            {
                var titleSize = g.MeasureString(title, fTitle);
                g.DrawString(title, fTitle, fb, box.X + (box.Width - titleSize.Width) / 2, box.Y + 20);

                var lines = subtitle.Split('\n');
                for (int i = 0; i < lines.Length; i++)
                {
                    var s = lines[i];
                    var w = g.MeasureString(s, fSub);
                    g.DrawString(s, fSub, fb, box.X + (box.Width - w.Width) / 2, box.Y + 80 + i * 22);
                }
            }
        }

        // ---------- Helpers ----------
        private int LoadHighScore()
        {
            try
            {
                if (File.Exists(highScoreFile))
                {
                    var txt = File.ReadAllText(highScoreFile).Trim();
                    if (int.TryParse(txt, out int v)) return v;
                }
            }
            catch { }
            return 0;
        }

        private void SaveHighScoreIfNeeded()
        {
            try
            {
                if (score > highScore)
                {
                    highScore = score;
                    File.WriteAllText(highScoreFile, highScore.ToString());
                    lblHighScore.Text = $"High Score: {highScore}";
                }
            }
            catch { }
        }

        private void UpdateUIState()
        {
            btnStart.Enabled = state == GameState.Menu || state == GameState.GameOver;
            btnPause.Enabled = state == GameState.Playing || state == GameState.Paused;
            btnRestart.Enabled = state == GameState.GameOver || state == GameState.Playing;
            progressNitro.Value = Math.Max(0, Math.Min(100, nitroCharge));
            lblLevel.Text = $"Level: {level}";
            lblScore.Text = $"Score: {score}";
        }

        // ---------- Extension drawing helpers -----------
        // Small utility methods for rounded rectangles
    }

    // small extension methods to draw rounded rectangles and fill them
    internal static class GraphicsExtensions
    {
        public static void FillRoundedRectangle(this Graphics g, Brush brush, RectangleF rect, float radius)
        {
            using (var path = RoundedRect(rect, radius))
            {
                g.FillPath(brush, path);
            }
        }

        public static void DrawRoundedRectangle(this Graphics g, Pen pen, RectangleF rect, float radius)
        {
            using (var path = RoundedRect(rect, radius))
            {
                g.DrawPath(pen, path);
            }
        }

        private static System.Drawing.Drawing2D.GraphicsPath RoundedRect(RectangleF baseRect, float radius)
        {
            float diameter = radius * 2;
            var path = new System.Drawing.Drawing2D.GraphicsPath();
            if (radius <= 0.0F)
            {
                path.AddRectangle(baseRect);
                path.CloseFigure();
                return path;
            }

            RectangleF arc = new RectangleF(baseRect.Location, new SizeF(diameter, diameter));
            // top left
            path.AddArc(arc, 180, 90);
            // top right
            arc.X = baseRect.Right - diameter;
            path.AddArc(arc, 270, 90);
            // bottom right
            arc.Y = baseRect.Bottom - diameter;
            path.AddArc(arc, 0, 90);
            // bottom left
            arc.X = baseRect.Left;
            path.AddArc(arc, 90, 90);
            path.CloseFigure();
            return path;
        }
        
    }
}
