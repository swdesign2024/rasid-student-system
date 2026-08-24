using System;
using System.Drawing;
using System.Windows.Forms;
using Tools;

namespace Rasid
{
    public class SplashScreenForm : BaseForm
    {
        private ProgressBar progressBar;
        private Timer timer;
        private int progressValue = 0;
        public SplashScreenForm()
        {
            this.Controls.Add(new SplashScreen());
            progressBar = funcHelper.CreateProgressBar();
            this.Controls.Add(progressBar);
            InitializeTimer();
        }

        private void InitializeTimer()
        {
            try { this.Icon = new Icon("images/icon.ico"); } catch (Exception ex) { MessageBox.Show(ex.ToString()); }
            timer = new Timer { Interval = 100 };
            timer.Tick += (sender, e) =>
            {
                if (progressValue < progressBar.Maximum)
                {
                    progressBar.Value = ++progressValue;
                }
                else
                {
                    timer.Stop();
                    this.Hide();
                    new LoginScreen().Show();
                }
            };
            timer.Start();
        }
    }
    public class SplashScreen : Panel
    {
        public SplashScreen()
        {
            this.Size = new Size(700, 380);
            this.Controls.Add(funcHelper.CreatePanel(DockStyle.Top, new Size(0, this.Height / 4), Color.FromArgb(6, 123, 164)));
            this.Controls.Add(funcHelper.CreatePictureBox(new Size(150, 150), new Point(450, 135), "images/logo.png"));
            this.Controls.Add(funcHelper.CreateLabel("راصــــــد", new Point(345, 160), 20));
            this.Controls.Add(funcHelper.CreateLabel("لحظـــة بلحــظة . تميز أكاديمي ", new Point(210, 220), 14));
            this.Controls.Add(funcHelper.CreateLabel("الإصدار: 001", new Point(525, 300), 12));
            this.Controls.Add(funcHelper.CreateLabel("صمم بواسطة: محمد صويلح 2025", new Point(420, 340), 10));
            this.Controls.Add(funcHelper.CreateLabel("Loading", new Point(15, 360), 9));
        }
    }
}
