namespace ElektronKitabxanaSistemi
{
    partial class HaqqindaForm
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
            // ---------- BAŞLIQ ----------
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblBasliq = new System.Windows.Forms.Label();
            this.lblAltBasliq = new System.Windows.Forms.Label();
            this.btnBagla = new System.Windows.Forms.Button();

            // ---------- KART ----------
            this.pnlCard = new System.Windows.Forms.Panel();
            this.picLogo = new System.Windows.Forms.PictureBox();
            this.picKitab = new System.Windows.Forms.PictureBox();
            this.lblAd = new System.Windows.Forms.Label();
            this.lblAlt = new System.Windows.Forms.Label();
            this.lblVersiya = new System.Windows.Forms.Label();
            this.pnlXett = new System.Windows.Forms.Panel();
            this.pnlInfo = new System.Windows.Forms.Panel();
            this.rtbInfo = new System.Windows.Forms.RichTextBox();
            this.lblZoom = new System.Windows.Forms.Label();
            this.trkZoom = new System.Windows.Forms.TrackBar();
            this.lblZoomDeyer = new System.Windows.Forms.Label();
            this.btnReng = new System.Windows.Forms.Button();
            this.btnSrift = new System.Windows.Forms.Button();
            this.btnSes = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.lblMuellif = new System.Windows.Forms.Label();
            this.lblFooter = new System.Windows.Forms.Label();

            this.pnlHeader.SuspendLayout();
            this.pnlCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picKitab)).BeginInit();
            this.pnlInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trkZoom)).BeginInit();
            this.SuspendLayout();

            // ============================================================
            // PƏNCƏRƏ
            // ============================================================
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = Theme.Bg;
            this.ClientSize = new System.Drawing.Size(920, 660);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.KeyPreview = true;
            this.Name = "HaqqindaForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Layihə haqqında — Elektron Kitabxana";
            this.Load += new System.EventHandler(this.HaqqindaForm_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.HaqqindaForm_KeyDown);

            // ============================================================
            // BAŞLIQ ZOLAĞI
            // ============================================================
            this.pnlHeader.BackColor = Theme.Surface;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(920, 64);
            this.pnlHeader.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlHeader_Paint);
            this.pnlHeader.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Basliq_MouseDown);

            this.lblBasliq.AutoSize = true;
            this.lblBasliq.BackColor = System.Drawing.Color.Transparent;
            this.lblBasliq.Font = new System.Drawing.Font(Theme.BasliqAilesi, 15F, System.Drawing.FontStyle.Bold);
            this.lblBasliq.ForeColor = Theme.TextDark;
            this.lblBasliq.Location = new System.Drawing.Point(26, 11);
            this.lblBasliq.Name = "lblBasliq";
            this.lblBasliq.Text = "Layihə haqqında";
            this.lblBasliq.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Basliq_MouseDown);

            this.lblAltBasliq.AutoSize = true;
            this.lblAltBasliq.BackColor = System.Drawing.Color.Transparent;
            this.lblAltBasliq.Font = new System.Drawing.Font(Theme.MetnAilesi, 8.25F);
            this.lblAltBasliq.ForeColor = Theme.TextMuted;
            this.lblAltBasliq.Location = new System.Drawing.Point(28, 39);
            this.lblAltBasliq.Name = "lblAltBasliq";
            this.lblAltBasliq.Text = "Elektron Kitabxana Sistemi — proqram təminatı, istifadə qaydası və müəllif";
            this.lblAltBasliq.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Basliq_MouseDown);

            this.btnBagla.BackColor = Theme.Surface;
            this.btnBagla.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBagla.FlatAppearance.BorderSize = 0;
            this.btnBagla.FlatAppearance.MouseDownBackColor = Theme.DangerSoft;
            this.btnBagla.FlatAppearance.MouseOverBackColor = Theme.DangerSoft;
            this.btnBagla.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBagla.Font = new System.Drawing.Font(Theme.MetnAilesi, 10.5F, System.Drawing.FontStyle.Bold);
            this.btnBagla.ForeColor = Theme.TextMuted;
            this.btnBagla.Location = new System.Drawing.Point(866, 15);
            this.btnBagla.Name = "btnBagla";
            this.btnBagla.Size = new System.Drawing.Size(34, 32);
            this.btnBagla.TabStop = false;
            this.btnBagla.Text = "✕";
            this.btnBagla.UseVisualStyleBackColor = false;
            this.btnBagla.Click += new System.EventHandler(this.btnBagla_Click);
            this.btnBagla.MouseEnter += new System.EventHandler(this.btnBagla_MouseEnter);
            this.btnBagla.MouseLeave += new System.EventHandler(this.btnBagla_MouseLeave);

            this.pnlHeader.Controls.Add(this.lblBasliq);
            this.pnlHeader.Controls.Add(this.lblAltBasliq);
            this.pnlHeader.Controls.Add(this.btnBagla);

            // ============================================================
            // AĞ KART
            // ============================================================
            this.pnlCard.BackColor = Theme.Surface;
            this.pnlCard.Location = new System.Drawing.Point(24, 78);
            this.pnlCard.Name = "pnlCard";
            this.pnlCard.Size = new System.Drawing.Size(872, 558);

            this.picLogo.BackColor = System.Drawing.Color.Transparent;
            this.picLogo.Location = new System.Drawing.Point(28, 20);
            this.picLogo.Name = "picLogo";
            this.picLogo.Size = new System.Drawing.Size(60, 60);
            this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLogo.TabStop = false;

            this.picKitab.BackColor = System.Drawing.Color.Transparent;
            this.picKitab.Location = new System.Drawing.Point(548, 18);
            this.picKitab.Name = "picKitab";
            this.picKitab.Size = new System.Drawing.Size(60, 60);
            this.picKitab.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picKitab.TabStop = false;

            this.lblAd.AutoSize = true;
            this.lblAd.BackColor = System.Drawing.Color.Transparent;
            this.lblAd.Font = new System.Drawing.Font(Theme.BasliqAilesi, 17F, System.Drawing.FontStyle.Bold);
            this.lblAd.ForeColor = Theme.TextDark;
            this.lblAd.Location = new System.Drawing.Point(102, 18);
            this.lblAd.Name = "lblAd";
            this.lblAd.Text = "Elektron Kitabxana Sistemi";

            this.lblAlt.AutoSize = true;
            this.lblAlt.BackColor = System.Drawing.Color.Transparent;
            this.lblAlt.Font = new System.Drawing.Font(Theme.MetnAilesi, 9F);
            this.lblAlt.ForeColor = Theme.TextMuted;
            this.lblAlt.Location = new System.Drawing.Point(104, 52);
            this.lblAlt.Name = "lblAlt";
            this.lblAlt.Text = "Emerald Shelf · Zümrüd Rəf — C# Windows Forms (NET 8) kurs layihəsi";

            this.lblVersiya.BackColor = System.Drawing.Color.Transparent;
            this.lblVersiya.Font = new System.Drawing.Font(Theme.MetnAilesi, 8.5F, System.Drawing.FontStyle.Bold);
            this.lblVersiya.ForeColor = Theme.AccentDark;
            this.lblVersiya.Location = new System.Drawing.Point(620, 26);
            this.lblVersiya.Name = "lblVersiya";
            this.lblVersiya.Size = new System.Drawing.Size(224, 20);
            this.lblVersiya.Text = "v1.0  ·  Emerald Shelf";
            this.lblVersiya.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            this.pnlXett.BackColor = Theme.Border;
            this.pnlXett.Location = new System.Drawing.Point(28, 94);
            this.pnlXett.Name = "pnlXett";
            this.pnlXett.Size = new System.Drawing.Size(816, 1);

            // Məlumat qutusu (açıq şalveyi fon + RichTextBox)
            this.pnlInfo.BackColor = Theme.SurfaceTint;
            this.pnlInfo.Location = new System.Drawing.Point(28, 108);
            this.pnlInfo.Name = "pnlInfo";
            this.pnlInfo.Size = new System.Drawing.Size(816, 326);

            this.rtbInfo.BackColor = Theme.SurfaceTint;
            this.rtbInfo.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.rtbInfo.DetectUrls = false;
            this.rtbInfo.Font = new System.Drawing.Font(Theme.MetnAilesi, 9.75F);
            this.rtbInfo.ForeColor = Theme.TextDark;
            this.rtbInfo.Location = new System.Drawing.Point(14, 12);
            this.rtbInfo.Name = "rtbInfo";
            this.rtbInfo.ReadOnly = true;
            this.rtbInfo.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.Vertical;
            this.rtbInfo.Size = new System.Drawing.Size(788, 302);
            this.rtbInfo.TabIndex = 0;
            this.rtbInfo.Text = "";

            this.pnlInfo.Controls.Add(this.rtbInfo);

            // Zoom və rəng/şrift idarəetmələri
            this.lblZoom.AutoSize = true;
            this.lblZoom.BackColor = System.Drawing.Color.Transparent;
            this.lblZoom.Font = new System.Drawing.Font(Theme.MetnAilesi, 8.75F, System.Drawing.FontStyle.Bold);
            this.lblZoom.ForeColor = Theme.TextSoft;
            this.lblZoom.Location = new System.Drawing.Point(30, 462);
            this.lblZoom.Name = "lblZoom";
            this.lblZoom.Text = "Mətn ölçüsü:";

            this.trkZoom.BackColor = Theme.Surface;
            this.trkZoom.Location = new System.Drawing.Point(118, 446);
            this.trkZoom.Maximum = 20;
            this.trkZoom.Minimum = 8;
            this.trkZoom.Name = "trkZoom";
            this.trkZoom.Size = new System.Drawing.Size(200, 40);
            this.trkZoom.TickFrequency = 2;
            this.trkZoom.Value = 10;
            this.trkZoom.Scroll += new System.EventHandler(this.trkZoom_Scroll);
            this.trkZoom.ValueChanged += new System.EventHandler(this.trkZoom_Scroll);

            this.lblZoomDeyer.BackColor = System.Drawing.Color.Transparent;
            this.lblZoomDeyer.Font = new System.Drawing.Font(Theme.MetnAilesi, 9.5F, System.Drawing.FontStyle.Bold);
            this.lblZoomDeyer.ForeColor = Theme.PrimaryText;
            this.lblZoomDeyer.Location = new System.Drawing.Point(326, 462);
            this.lblZoomDeyer.Name = "lblZoomDeyer";
            this.lblZoomDeyer.Size = new System.Drawing.Size(60, 20);
            this.lblZoomDeyer.Text = "100%";

            this.btnReng.BackColor = Theme.PrimarySoft;
            this.btnReng.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReng.FlatAppearance.BorderSize = 0;
            this.btnReng.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReng.Font = new System.Drawing.Font(Theme.MetnAilesi, 8.75F, System.Drawing.FontStyle.Bold);
            this.btnReng.ForeColor = Theme.PrimaryText;
            this.btnReng.Location = new System.Drawing.Point(444, 450);
            this.btnReng.Name = "btnReng";
            this.btnReng.Size = new System.Drawing.Size(104, 36);
            this.btnReng.Text = "Rəng";
            this.btnReng.UseVisualStyleBackColor = false;
            this.btnReng.Click += new System.EventHandler(this.btnReng_Click);

            this.btnSrift.BackColor = Theme.AccentSoft;
            this.btnSrift.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSrift.FlatAppearance.BorderSize = 0;
            this.btnSrift.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSrift.Font = new System.Drawing.Font(Theme.MetnAilesi, 8.75F, System.Drawing.FontStyle.Bold);
            this.btnSrift.ForeColor = Theme.AccentDark;
            this.btnSrift.Location = new System.Drawing.Point(556, 450);
            this.btnSrift.Name = "btnSrift";
            this.btnSrift.Size = new System.Drawing.Size(104, 36);
            this.btnSrift.Text = "Şrift";
            this.btnSrift.UseVisualStyleBackColor = false;
            this.btnSrift.Click += new System.EventHandler(this.btnSrift_Click);

            this.btnSes.BackColor = Theme.BlueSoft;
            this.btnSes.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSes.FlatAppearance.BorderSize = 0;
            this.btnSes.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSes.Font = new System.Drawing.Font(Theme.MetnAilesi, 8.5F, System.Drawing.FontStyle.Bold);
            this.btnSes.ForeColor = Theme.BlueText;
            this.btnSes.Location = new System.Drawing.Point(668, 450);
            this.btnSes.Name = "btnSes";
            this.btnSes.Size = new System.Drawing.Size(88, 36);
            this.btnSes.Text = "Səs testi";
            this.btnSes.UseVisualStyleBackColor = false;
            this.btnSes.Click += new System.EventHandler(this.btnSes_Click);

            this.btnReset.BackColor = Theme.SoftGrayBg;
            this.btnReset.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReset.FlatAppearance.BorderSize = 0;
            this.btnReset.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReset.Font = new System.Drawing.Font(Theme.MetnAilesi, 8.5F, System.Drawing.FontStyle.Bold);
            this.btnReset.ForeColor = Theme.SoftGrayText;
            this.btnReset.Location = new System.Drawing.Point(764, 450);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(84, 36);
            this.btnReset.Text = "Sıfırla";
            this.btnReset.UseVisualStyleBackColor = false;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);

            // Müəllif və alt yazı
            this.lblMuellif.BackColor = System.Drawing.Color.Transparent;
            this.lblMuellif.Font = new System.Drawing.Font(Theme.MetnAilesi, 10F, System.Drawing.FontStyle.Bold);
            this.lblMuellif.ForeColor = Theme.TextDark;
            this.lblMuellif.Location = new System.Drawing.Point(28, 502);
            this.lblMuellif.Name = "lblMuellif";
            this.lblMuellif.Size = new System.Drawing.Size(816, 24);
            this.lblMuellif.Text = "Hazırladı: [Ad Soyad]   |   Qrup: [Qrup nömrəsi]";
            this.lblMuellif.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.lblFooter.BackColor = System.Drawing.Color.Transparent;
            this.lblFooter.Font = new System.Drawing.Font(Theme.MetnAilesi, 7.75F);
            this.lblFooter.ForeColor = Theme.TextMuted;
            this.lblFooter.Location = new System.Drawing.Point(28, 528);
            this.lblFooter.Name = "lblFooter";
            this.lblFooter.Size = new System.Drawing.Size(816, 18);
            this.lblFooter.Text = "© 2026 Elektron Kitabxana Sistemi  ·  Bütün məlumatlar yerli Data qovluğunda saxlanılır";
            this.lblFooter.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.pnlCard.Controls.Add(this.picKitab);
            this.pnlCard.Controls.Add(this.picLogo);
            this.pnlCard.Controls.Add(this.lblAd);
            this.pnlCard.Controls.Add(this.lblAlt);
            this.pnlCard.Controls.Add(this.lblVersiya);
            this.pnlCard.Controls.Add(this.pnlXett);
            this.pnlCard.Controls.Add(this.pnlInfo);
            this.pnlCard.Controls.Add(this.lblZoom);
            this.pnlCard.Controls.Add(this.trkZoom);
            this.pnlCard.Controls.Add(this.lblZoomDeyer);
            this.pnlCard.Controls.Add(this.btnReng);
            this.pnlCard.Controls.Add(this.btnSrift);
            this.pnlCard.Controls.Add(this.btnSes);
            this.pnlCard.Controls.Add(this.btnReset);
            this.pnlCard.Controls.Add(this.lblMuellif);
            this.pnlCard.Controls.Add(this.lblFooter);

            // ============================================================
            // FORMA ƏLAVƏ ET
            // ============================================================
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.pnlCard);

            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picKitab)).EndInit();
            this.pnlInfo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.trkZoom)).EndInit();
            this.pnlCard.ResumeLayout(false);
            this.pnlCard.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblBasliq;
        private System.Windows.Forms.Label lblAltBasliq;
        private System.Windows.Forms.Button btnBagla;
        private System.Windows.Forms.Panel pnlCard;
        private System.Windows.Forms.PictureBox picLogo;
        private System.Windows.Forms.PictureBox picKitab;
        private System.Windows.Forms.Label lblAd;
        private System.Windows.Forms.Label lblAlt;
        private System.Windows.Forms.Label lblVersiya;
        private System.Windows.Forms.Panel pnlXett;
        private System.Windows.Forms.Panel pnlInfo;
        private System.Windows.Forms.RichTextBox rtbInfo;
        private System.Windows.Forms.Label lblZoom;
        private System.Windows.Forms.TrackBar trkZoom;
        private System.Windows.Forms.Label lblZoomDeyer;
        private System.Windows.Forms.Button btnReng;
        private System.Windows.Forms.Button btnSrift;
        private System.Windows.Forms.Button btnSes;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Label lblMuellif;
        private System.Windows.Forms.Label lblFooter;
    }
}
