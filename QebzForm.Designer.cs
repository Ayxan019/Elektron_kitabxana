namespace ElektronKitabxanaSistemi
{
    partial class QebzForm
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
            this.btnX = new System.Windows.Forms.Button();

            // ---------- QƏBZ VƏRƏQİ ----------
            this.pnlPaper = new System.Windows.Forms.Panel();
            this.rtbQebz = new System.Windows.Forms.RichTextBox();

            // ---------- DÜYMƏLƏR ----------
            this.btnCap = new System.Windows.Forms.Button();
            this.btnSaxla = new System.Windows.Forms.Button();
            this.btnBagla = new System.Windows.Forms.Button();
            this.lblFooter = new System.Windows.Forms.Label();

            this.pnlHeader.SuspendLayout();
            this.pnlPaper.SuspendLayout();
            this.SuspendLayout();

            // ============================================================
            // PƏNCƏRƏ
            // ============================================================
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = Theme.Bg;
            this.ClientSize = new System.Drawing.Size(560, 640);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.KeyPreview = true;
            this.Name = "QebzForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Kitab veriliş qəbzi";
            this.Load += new System.EventHandler(this.QebzForm_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.QebzForm_KeyDown);

            // ============================================================
            // BAŞLIQ ZOLAĞI
            // ============================================================
            this.pnlHeader.BackColor = Theme.Surface;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(560, 64);
            this.pnlHeader.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlHeader_Paint);
            this.pnlHeader.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Basliq_MouseDown);

            this.lblBasliq.AutoSize = true;
            this.lblBasliq.BackColor = System.Drawing.Color.Transparent;
            this.lblBasliq.Font = new System.Drawing.Font(Theme.BasliqAilesi, 15F, System.Drawing.FontStyle.Bold);
            this.lblBasliq.ForeColor = Theme.TextDark;
            this.lblBasliq.Location = new System.Drawing.Point(24, 11);
            this.lblBasliq.Name = "lblBasliq";
            this.lblBasliq.Text = "Kitab veriliş qəbzi";
            this.lblBasliq.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Basliq_MouseDown);

            this.lblAltBasliq.AutoEllipsis = true;
            this.lblAltBasliq.BackColor = System.Drawing.Color.Transparent;
            this.lblAltBasliq.Font = new System.Drawing.Font(Theme.MetnAilesi, 8.25F);
            this.lblAltBasliq.ForeColor = Theme.TextMuted;
            this.lblAltBasliq.Location = new System.Drawing.Point(26, 39);
            this.lblAltBasliq.Name = "lblAltBasliq";
            this.lblAltBasliq.Size = new System.Drawing.Size(466, 16);
            this.lblAltBasliq.Text = "Qəbz çap edilə və ya TXT faylı kimi saxlanıla bilər";
            this.lblAltBasliq.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Basliq_MouseDown);

            this.btnX.BackColor = Theme.Surface;
            this.btnX.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnX.FlatAppearance.BorderSize = 0;
            this.btnX.FlatAppearance.MouseDownBackColor = Theme.DangerSoft;
            this.btnX.FlatAppearance.MouseOverBackColor = Theme.DangerSoft;
            this.btnX.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnX.Font = new System.Drawing.Font(Theme.MetnAilesi, 10.5F, System.Drawing.FontStyle.Bold);
            this.btnX.ForeColor = Theme.TextMuted;
            this.btnX.Location = new System.Drawing.Point(504, 15);
            this.btnX.Name = "btnX";
            this.btnX.Size = new System.Drawing.Size(34, 32);
            this.btnX.TabStop = false;
            this.btnX.Text = "✕";
            this.btnX.UseVisualStyleBackColor = false;
            this.btnX.Click += new System.EventHandler(this.btnX_Click);
            this.btnX.MouseEnter += new System.EventHandler(this.btnX_MouseEnter);
            this.btnX.MouseLeave += new System.EventHandler(this.btnX_MouseLeave);

            this.pnlHeader.Controls.Add(this.lblBasliq);
            this.pnlHeader.Controls.Add(this.lblAltBasliq);
            this.pnlHeader.Controls.Add(this.btnX);

            // ============================================================
            // QƏBZ VƏRƏQİ (ağ kart + RichTextBox)
            // ============================================================
            this.pnlPaper.BackColor = Theme.Surface;
            this.pnlPaper.Location = new System.Drawing.Point(24, 78);
            this.pnlPaper.Name = "pnlPaper";
            this.pnlPaper.Size = new System.Drawing.Size(512, 468);

            this.rtbQebz.BackColor = Theme.Surface;
            this.rtbQebz.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.rtbQebz.DetectUrls = false;
            this.rtbQebz.Font = new System.Drawing.Font(Theme.MonoAilesi, 8.75F);
            this.rtbQebz.ForeColor = Theme.TextDark;
            this.rtbQebz.Location = new System.Drawing.Point(12, 10);
            this.rtbQebz.Name = "rtbQebz";
            this.rtbQebz.ReadOnly = true;
            this.rtbQebz.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.Vertical;
            this.rtbQebz.Size = new System.Drawing.Size(488, 448);
            this.rtbQebz.TabIndex = 0;
            this.rtbQebz.Text = "";

            this.pnlPaper.Controls.Add(this.rtbQebz);

            // ============================================================
            // DÜYMƏLƏR VƏ ALT YAZI
            // ============================================================
            this.btnCap.BackColor = Theme.Primary;
            this.btnCap.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCap.FlatAppearance.BorderSize = 0;
            this.btnCap.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCap.Font = new System.Drawing.Font(Theme.MetnAilesi, 9.5F, System.Drawing.FontStyle.Bold);
            this.btnCap.ForeColor = System.Drawing.Color.White;
            this.btnCap.ImageAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnCap.Location = new System.Drawing.Point(24, 560);
            this.btnCap.Name = "btnCap";
            this.btnCap.Size = new System.Drawing.Size(160, 40);
            this.btnCap.Text = "Çap et";
            this.btnCap.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnCap.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnCap.UseVisualStyleBackColor = false;
            this.btnCap.Click += new System.EventHandler(this.btnCap_Click);

            this.btnSaxla.BackColor = Theme.AccentSoft;
            this.btnSaxla.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSaxla.FlatAppearance.BorderSize = 0;
            this.btnSaxla.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaxla.Font = new System.Drawing.Font(Theme.MetnAilesi, 9.5F, System.Drawing.FontStyle.Bold);
            this.btnSaxla.ForeColor = Theme.AccentDark;
            this.btnSaxla.ImageAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnSaxla.Location = new System.Drawing.Point(200, 560);
            this.btnSaxla.Name = "btnSaxla";
            this.btnSaxla.Size = new System.Drawing.Size(160, 40);
            this.btnSaxla.Text = "TXT kimi saxla";
            this.btnSaxla.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnSaxla.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnSaxla.UseVisualStyleBackColor = false;
            this.btnSaxla.Click += new System.EventHandler(this.btnSaxla_Click);

            this.btnBagla.BackColor = Theme.SoftGrayBg;
            this.btnBagla.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBagla.FlatAppearance.BorderSize = 0;
            this.btnBagla.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBagla.Font = new System.Drawing.Font(Theme.MetnAilesi, 9.5F, System.Drawing.FontStyle.Bold);
            this.btnBagla.ForeColor = Theme.SoftGrayText;
            this.btnBagla.Location = new System.Drawing.Point(376, 560);
            this.btnBagla.Name = "btnBagla";
            this.btnBagla.Size = new System.Drawing.Size(160, 40);
            this.btnBagla.Text = "Bağla";
            this.btnBagla.UseVisualStyleBackColor = false;
            this.btnBagla.Click += new System.EventHandler(this.btnBagla_Click);

            this.lblFooter.BackColor = System.Drawing.Color.Transparent;
            this.lblFooter.Font = new System.Drawing.Font(Theme.MetnAilesi, 7.5F);
            this.lblFooter.ForeColor = Theme.TextMuted;
            this.lblFooter.Location = new System.Drawing.Point(24, 610);
            this.lblFooter.Name = "lblFooter";
            this.lblFooter.Size = new System.Drawing.Size(512, 16);
            this.lblFooter.Text = "Qəbz Elektron Kitabxana Sistemi tərəfindən avtomatik yaradılmışdır";
            this.lblFooter.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // ============================================================
            // FORMA ƏLAVƏ ET
            // ============================================================
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.pnlPaper);
            this.Controls.Add(this.btnCap);
            this.Controls.Add(this.btnSaxla);
            this.Controls.Add(this.btnBagla);
            this.Controls.Add(this.lblFooter);

            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlPaper.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblBasliq;
        private System.Windows.Forms.Label lblAltBasliq;
        private System.Windows.Forms.Button btnX;
        private System.Windows.Forms.Panel pnlPaper;
        private System.Windows.Forms.RichTextBox rtbQebz;
        private System.Windows.Forms.Button btnCap;
        private System.Windows.Forms.Button btnSaxla;
        private System.Windows.Forms.Button btnBagla;
        private System.Windows.Forms.Label lblFooter;
    }
}
