namespace CarGame
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel panelRoad;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Button btnPause;
        private System.Windows.Forms.Button btnRestart;
        private System.Windows.Forms.Label lblScore;
        private System.Windows.Forms.Label lblHighScore;
        private System.Windows.Forms.ProgressBar progressNitro;
        private System.Windows.Forms.Label lblLevel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            this.panelRoad = new System.Windows.Forms.Panel();
            this.btnStart = new System.Windows.Forms.Button();
            this.btnPause = new System.Windows.Forms.Button();
            this.btnRestart = new System.Windows.Forms.Button();
            this.lblScore = new System.Windows.Forms.Label();
            this.lblHighScore = new System.Windows.Forms.Label();
            this.progressNitro = new System.Windows.Forms.ProgressBar();
            this.lblLevel = new System.Windows.Forms.Label();
            this.SuspendLayout();

            // 
            // panelRoad
            // 
            this.panelRoad.BackColor = System.Drawing.Color.Gray;
            this.panelRoad.Location = new System.Drawing.Point(20, 20);
            this.panelRoad.Name = "panelRoad";
            this.panelRoad.Size = new System.Drawing.Size(520, 720);
            this.panelRoad.TabIndex = 0;
            this.panelRoad.Paint += new System.Windows.Forms.PaintEventHandler(this.panelRoad_Paint);

            // 
            // btnStart
            // 
            this.btnStart.BackColor = System.Drawing.Color.LightGreen;
            this.btnStart.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnStart.Location = new System.Drawing.Point(570, 50);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(150, 40);
            this.btnStart.TabIndex = 1;
            this.btnStart.Text = "Start Game";
            this.btnStart.UseVisualStyleBackColor = false;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);

            // 
            // btnPause
            // 
            this.btnPause.BackColor = System.Drawing.Color.Khaki;
            this.btnPause.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnPause.Location = new System.Drawing.Point(570, 110);
            this.btnPause.Name = "btnPause";
            this.btnPause.Size = new System.Drawing.Size(150, 40);
            this.btnPause.TabIndex = 2;
            this.btnPause.Text = "Pause (P)";
            this.btnPause.UseVisualStyleBackColor = false;
            this.btnPause.Click += new System.EventHandler(this.btnPause_Click);

            // 
            // btnRestart
            // 
            this.btnRestart.BackColor = System.Drawing.Color.LightCoral;
            this.btnRestart.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnRestart.Location = new System.Drawing.Point(570, 170);
            this.btnRestart.Name = "btnRestart";
            this.btnRestart.Size = new System.Drawing.Size(150, 40);
            this.btnRestart.TabIndex = 3;
            this.btnRestart.Text = "Restart (R)";
            this.btnRestart.UseVisualStyleBackColor = false;
            this.btnRestart.Click += new System.EventHandler(this.btnRestart_Click);

            // 
            // lblScore
            // 
            this.lblScore.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblScore.ForeColor = System.Drawing.Color.White;
            this.lblScore.Location = new System.Drawing.Point(570, 250);
            this.lblScore.Name = "lblScore";
            this.lblScore.Size = new System.Drawing.Size(180, 30);
            this.lblScore.TabIndex = 4;
            this.lblScore.Text = "Score: 0";

            // 
            // lblHighScore
            // 
            this.lblHighScore.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblHighScore.ForeColor = System.Drawing.Color.Gold;
            this.lblHighScore.Location = new System.Drawing.Point(570, 290);
            this.lblHighScore.Name = "lblHighScore";
            this.lblHighScore.Size = new System.Drawing.Size(200, 30);
            this.lblHighScore.TabIndex = 5;
            this.lblHighScore.Text = "High Score: 0";

            // 
            // progressNitro
            // 
            this.progressNitro.Location = new System.Drawing.Point(570, 360);
            this.progressNitro.Maximum = 100;
            this.progressNitro.Name = "progressNitro";
            this.progressNitro.Size = new System.Drawing.Size(150, 20);
            this.progressNitro.TabIndex = 6;

            // 
            // lblLevel
            // 
            this.lblLevel.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblLevel.ForeColor = System.Drawing.Color.White;
            this.lblLevel.Location = new System.Drawing.Point(570, 320);
            this.lblLevel.Name = "lblLevel";
            this.lblLevel.Size = new System.Drawing.Size(180, 30);
            this.lblLevel.TabIndex = 7;
            this.lblLevel.Text = "Level: 1";

            // 
            // Form1
            // 
            this.BackColor = System.Drawing.Color.Black;
            this.ClientSize = new System.Drawing.Size(770, 760);
            this.Controls.Add(this.lblLevel);
            this.Controls.Add(this.progressNitro);
            this.Controls.Add(this.lblHighScore);
            this.Controls.Add(this.lblScore);
            this.Controls.Add(this.btnRestart);
            this.Controls.Add(this.btnPause);
            this.Controls.Add(this.btnStart);
            this.Controls.Add(this.panelRoad);
            this.Name = "Form1";
            this.Text = "Car Game - Windows Forms";
            this.ResumeLayout(false);

        }
        #endregion
    }
}
