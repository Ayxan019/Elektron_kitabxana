namespace ElektronKitabxanaSistemi
{
    partial class SplashForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.picLogo = new System.Windows.Forms.PictureBox();
            this.lblBasliq = new System.Windows.Forms.Label();
            this.lblAlt = new System.Windows.Forms.Label();
            this.pnlProgress = new System.Windows.Forms.Panel();
            this.lblFaiz = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.lblFooter = new System.Windows.Forms.Label();
            this.timer1 = new System.Windows.Forms.Timer(this.components);

            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = Theme.Bg;
            this.ClientSize = new System.Drawing.Size(440, 330);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "SplashForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Yüklənir...";
            this.Paint += new System.Windows.Forms.PaintEventHandler(this.SplashForm_Paint);
            this.Load += new System.EventHandler(this.SplashForm_Load);

            this.picLogo.BackColor = System.Drawing.Color.Transparent;
            this.picLogo.Location = new System.Drawing.Point(178, 34);
            this.picLogo.Name = "picLogo";
            this.picLogo.Size = new System.Drawing.Size(84, 84);
            this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLogo.TabStop = false;

            this.lblBasliq.BackColor = System.Drawing.Color.Transparent;
            this.lblBasliq.Font = new System.Drawing.Font(Theme.BasliqAilesi, 17F, System.Drawing.FontStyle.Bold);
            this.lblBasliq.ForeColor = Theme.TextDark;
            this.lblBasliq.Location = new System.Drawing.Point(40, 128);
            this.lblBasliq.Name = "lblBasliq";
            this.lblBasliq.Size = new System.Drawing.Size(360, 30);
            this.lblBasliq.Text = "Elektron Kitabxana";
            this.lblBasliq.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.lblAlt.BackColor = System.Drawing.Color.Transparent;
            this.lblAlt.Font = new System.Drawing.Font(Theme.MetnAilesi, 8.5F);
            this.lblAlt.ForeColor = Theme.TextMuted;
            this.lblAlt.Location = new System.Drawing.Point(40, 162);
            this.lblAlt.Name = "lblAlt";
            this.lblAlt.Size = new System.Drawing.Size(360, 18);
            this.lblAlt.Text = "Rəqəmsal kitabxana yüklənir...";
            this.lblAlt.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.pnlProgress.BackColor = Theme.Bg;
            this.pnlProgress.Location = new System.Drawing.Point(56, 198);
            this.pnlProgress.Name = "pnlProgress";
            this.pnlProgress.Size = new System.Drawing.Size(328, 10);
            this.pnlProgress.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlProgress_Paint);

            this.lblFaiz.BackColor = System.Drawing.Color.Transparent;
            this.lblFaiz.Font = new System.Drawing.Font(Theme.MetnAilesi, 8.25F, System.Drawing.FontStyle.Bold);
            this.lblFaiz.ForeColor = Theme.PrimaryDark;
            this.lblFaiz.Location = new System.Drawing.Point(56, 214);
            this.lblFaiz.Name = "lblFaiz";
            this.lblFaiz.Size = new System.Drawing.Size(328, 18);
            this.lblFaiz.Text = "0%";
            this.lblFaiz.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.lblStatus.BackColor = System.Drawing.Color.Transparent;
            this.lblStatus.Font = new System.Drawing.Font(Theme.MetnAilesi, 8.75F);
            this.lblStatus.ForeColor = Theme.TextSoft;
            this.lblStatus.Location = new System.Drawing.Point(40, 246);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(360, 20);
            this.lblStatus.Text = "Kitab kataloqu hazırlanır...";
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.lblFooter.BackColor = System.Drawing.Color.Transparent;
            this.lblFooter.Font = new System.Drawing.Font(Theme.MetnAilesi, 7.5F);
            this.lblFooter.ForeColor = Theme.TextMuted;
            this.lblFooter.Location = new System.Drawing.Point(40, 294);
            this.lblFooter.Name = "lblFooter";
            this.lblFooter.Size = new System.Drawing.Size(360, 16);
            this.lblFooter.Text = "Emerald Shelf · v1.0";
            this.lblFooter.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.timer1.Interval = 30;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);

            this.Controls.Add(this.picLogo);
            this.Controls.Add(this.lblBasliq);
            this.Controls.Add(this.lblAlt);
            this.Controls.Add(this.pnlProgress);
            this.Controls.Add(this.lblFaiz);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.lblFooter);
        }

        #endregion

        private System.Windows.Forms.PictureBox picLogo;
        private System.Windows.Forms.Label lblBasliq;
        private System.Windows.Forms.Label lblAlt;
        private System.Windows.Forms.Panel pnlProgress;
        private System.Windows.Forms.Label lblFaiz;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblFooter;
        private System.Windows.Forms.Timer timer1;
    }
}
