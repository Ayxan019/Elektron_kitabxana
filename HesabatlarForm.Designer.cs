namespace ElektronKitabxanaSistemi
{
    partial class HesabatlarForm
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
            System.Windows.Forms.DataGridViewCellStyle basliqStill = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle setirStill = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle ortaStill = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle ortaBasliqStill = new System.Windows.Forms.DataGridViewCellStyle();

            // ---------- BAŞLIQ ----------
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblBasliq = new System.Windows.Forms.Label();
            this.lblAltBasliq = new System.Windows.Forms.Label();
            this.btnBagla = new System.Windows.Forms.Button();

            // ---------- SÜZGƏC KARTI ----------
            this.pnlFilter = new System.Windows.Forms.Panel();
            this.lblBas = new System.Windows.Forms.Label();
            this.dtpBas = new System.Windows.Forms.DateTimePicker();
            this.lblSon = new System.Windows.Forms.Label();
            this.dtpSon = new System.Windows.Forms.DateTimePicker();
            this.lblStatus = new System.Windows.Forms.Label();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.lblJanr = new System.Windows.Forms.Label();
            this.cmbJanr = new System.Windows.Forms.ComboBox();
            this.btnTxt = new System.Windows.Forms.Button();
            this.btnCap = new System.Windows.Forms.Button();
            this.btnSifirla = new System.Windows.Forms.Button();

            // ---------- STATİSTİKA KARTLARI ----------
            this.pnlStat1 = new System.Windows.Forms.Panel();
            this.lblStat1Title = new System.Windows.Forms.Label();
            this.lblStat1Value = new System.Windows.Forms.Label();
            this.lblStat1Sub = new System.Windows.Forms.Label();
            this.picStat1 = new System.Windows.Forms.PictureBox();
            this.pnlStat2 = new System.Windows.Forms.Panel();
            this.lblStat2Title = new System.Windows.Forms.Label();
            this.lblStat2Value = new System.Windows.Forms.Label();
            this.lblStat2Sub = new System.Windows.Forms.Label();
            this.picStat2 = new System.Windows.Forms.PictureBox();
            this.pnlStat3 = new System.Windows.Forms.Panel();
            this.lblStat3Title = new System.Windows.Forms.Label();
            this.lblStat3Value = new System.Windows.Forms.Label();
            this.lblStat3Sub = new System.Windows.Forms.Label();
            this.picStat3 = new System.Windows.Forms.PictureBox();
            this.pnlStat4 = new System.Windows.Forms.Panel();
            this.lblStat4Title = new System.Windows.Forms.Label();
            this.lblStat4Value = new System.Windows.Forms.Label();
            this.lblStat4Sub = new System.Windows.Forms.Label();
            this.picStat4 = new System.Windows.Forms.PictureBox();

            // ---------- JANR DİAQRAHI ----------
            this.pnlChart = new System.Windows.Forms.Panel();
            this.lblChartTitle = new System.Windows.Forms.Label();
            this.lblChartAlt = new System.Windows.Forms.Label();

            // ---------- TOP KİTABLAR ----------
            this.pnlTop = new System.Windows.Forms.Panel();
            this.lblTopTitle = new System.Windows.Forms.Label();
            this.lblTopAlt = new System.Windows.Forms.Label();

            // ---------- TOP OXUCULAR ----------
            this.pnlReaders = new System.Windows.Forms.Panel();
            this.lblReadersTitle = new System.Windows.Forms.Label();
            this.lblReadersAlt = new System.Windows.Forms.Label();

            // ---------- CƏDVƏL KARTI ----------
            this.pnlGridCard = new System.Windows.Forms.Panel();
            this.lblGridTitle = new System.Windows.Forms.Label();
            this.lblGridAlt = new System.Windows.Forms.Label();
            this.dgvHesabat = new System.Windows.Forms.DataGridView();
            this.colHNomre = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHOxucu = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHKitab = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHVerilib = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();

            this.pnlHeader.SuspendLayout();
            this.pnlFilter.SuspendLayout();
            this.pnlStat1.SuspendLayout();
            this.pnlStat2.SuspendLayout();
            this.pnlStat3.SuspendLayout();
            this.pnlStat4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picStat1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picStat2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picStat3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picStat4)).BeginInit();
            this.pnlChart.SuspendLayout();
            this.pnlTop.SuspendLayout();
            this.pnlReaders.SuspendLayout();
            this.pnlGridCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHesabat)).BeginInit();
            this.SuspendLayout();

            // ============================================================
            // PƏNCƏRƏ
            // ============================================================
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = Theme.Bg;
            this.ClientSize = new System.Drawing.Size(1220, 800);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.KeyPreview = true;
            this.Name = "HesabatlarForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Hesabatlar — Elektron Kitabxana";
            this.Load += new System.EventHandler(this.HesabatlarForm_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.HesabatlarForm_KeyDown);

            // ============================================================
            // BAŞLIQ ZOLAĞI
            // ============================================================
            this.pnlHeader.BackColor = Theme.Surface;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1220, 64);
            this.pnlHeader.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlHeader_Paint);
            this.pnlHeader.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Basliq_MouseDown);

            this.lblBasliq.AutoSize = true;
            this.lblBasliq.BackColor = System.Drawing.Color.Transparent;
            this.lblBasliq.Font = new System.Drawing.Font(Theme.BasliqAilesi, 15F, System.Drawing.FontStyle.Bold);
            this.lblBasliq.ForeColor = Theme.TextDark;
            this.lblBasliq.Location = new System.Drawing.Point(26, 11);
            this.lblBasliq.Name = "lblBasliq";
            this.lblBasliq.Text = "Hesabatlar";
            this.lblBasliq.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Basliq_MouseDown);

            this.lblAltBasliq.AutoSize = true;
            this.lblAltBasliq.BackColor = System.Drawing.Color.Transparent;
            this.lblAltBasliq.Font = new System.Drawing.Font(Theme.MetnAilesi, 8.25F);
            this.lblAltBasliq.ForeColor = Theme.TextMuted;
            this.lblAltBasliq.Location = new System.Drawing.Point(28, 39);
            this.lblAltBasliq.Name = "lblAltBasliq";
            this.lblAltBasliq.Text = "Dövr, status və janr üzrə hesabat: canlı statistika, diaqramlar, TXT ixracı və çap";
            this.lblAltBasliq.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Basliq_MouseDown);

            this.btnBagla.BackColor = Theme.Surface;
            this.btnBagla.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBagla.FlatAppearance.BorderSize = 0;
            this.btnBagla.FlatAppearance.MouseDownBackColor = Theme.DangerSoft;
            this.btnBagla.FlatAppearance.MouseOverBackColor = Theme.DangerSoft;
            this.btnBagla.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBagla.Font = new System.Drawing.Font(Theme.MetnAilesi, 10.5F, System.Drawing.FontStyle.Bold);
            this.btnBagla.ForeColor = Theme.TextMuted;
            this.btnBagla.Location = new System.Drawing.Point(1166, 15);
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
            // SÜZGƏC KARTI
            // ============================================================
            this.pnlFilter.BackColor = Theme.Surface;
            this.pnlFilter.Location = new System.Drawing.Point(24, 78);
            this.pnlFilter.Name = "pnlFilter";
            this.pnlFilter.Size = new System.Drawing.Size(1172, 76);

            this.lblBas.AutoSize = true;
            this.lblBas.BackColor = System.Drawing.Color.Transparent;
            this.lblBas.Font = new System.Drawing.Font(Theme.MetnAilesi, 8.25F, System.Drawing.FontStyle.Bold);
            this.lblBas.ForeColor = Theme.TextSoft;
            this.lblBas.Location = new System.Drawing.Point(20, 13);
            this.lblBas.Name = "lblBas";
            this.lblBas.Text = "Başlanğıc tarix";

            this.dtpBas.CalendarForeColor = Theme.TextDark;
            this.dtpBas.CalendarTitleBackColor = Theme.PrimaryDark;
            this.dtpBas.CalendarTitleForeColor = System.Drawing.Color.White;
            this.dtpBas.CustomFormat = "dd.MM.yyyy";
            this.dtpBas.Font = new System.Drawing.Font(Theme.MetnAilesi, 9.5F);
            this.dtpBas.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpBas.Location = new System.Drawing.Point(20, 34);
            this.dtpBas.Name = "dtpBas";
            this.dtpBas.Size = new System.Drawing.Size(140, 24);
            this.dtpBas.ValueChanged += new System.EventHandler(this.Tarix_Deyisdi);

            this.lblSon.AutoSize = true;
            this.lblSon.BackColor = System.Drawing.Color.Transparent;
            this.lblSon.Font = new System.Drawing.Font(Theme.MetnAilesi, 8.25F, System.Drawing.FontStyle.Bold);
            this.lblSon.ForeColor = Theme.TextSoft;
            this.lblSon.Location = new System.Drawing.Point(176, 13);
            this.lblSon.Name = "lblSon";
            this.lblSon.Text = "Son tarix";

            this.dtpSon.CalendarForeColor = Theme.TextDark;
            this.dtpSon.CalendarTitleBackColor = Theme.PrimaryDark;
            this.dtpSon.CalendarTitleForeColor = System.Drawing.Color.White;
            this.dtpSon.CustomFormat = "dd.MM.yyyy";
            this.dtpSon.Font = new System.Drawing.Font(Theme.MetnAilesi, 9.5F);
            this.dtpSon.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpSon.Location = new System.Drawing.Point(176, 34);
            this.dtpSon.Name = "dtpSon";
            this.dtpSon.Size = new System.Drawing.Size(140, 24);
            this.dtpSon.ValueChanged += new System.EventHandler(this.Tarix_Deyisdi);

            this.lblStatus.AutoSize = true;
            this.lblStatus.BackColor = System.Drawing.Color.Transparent;
            this.lblStatus.Font = new System.Drawing.Font(Theme.MetnAilesi, 8.25F, System.Drawing.FontStyle.Bold);
            this.lblStatus.ForeColor = Theme.TextSoft;
            this.lblStatus.Location = new System.Drawing.Point(332, 13);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Text = "Status";

            this.cmbStatus.BackColor = Theme.InputBg;
            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbStatus.Font = new System.Drawing.Font(Theme.MetnAilesi, 9.5F);
            this.cmbStatus.ForeColor = Theme.TextDark;
            this.cmbStatus.Location = new System.Drawing.Point(332, 34);
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.Size = new System.Drawing.Size(150, 25);
            this.cmbStatus.SelectedIndexChanged += new System.EventHandler(this.Filter_Deyisdi);

            this.lblJanr.AutoSize = true;
            this.lblJanr.BackColor = System.Drawing.Color.Transparent;
            this.lblJanr.Font = new System.Drawing.Font(Theme.MetnAilesi, 8.25F, System.Drawing.FontStyle.Bold);
            this.lblJanr.ForeColor = Theme.TextSoft;
            this.lblJanr.Location = new System.Drawing.Point(498, 13);
            this.lblJanr.Name = "lblJanr";
            this.lblJanr.Text = "Janr";

            this.cmbJanr.BackColor = Theme.InputBg;
            this.cmbJanr.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbJanr.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbJanr.Font = new System.Drawing.Font(Theme.MetnAilesi, 9.5F);
            this.cmbJanr.ForeColor = Theme.TextDark;
            this.cmbJanr.Location = new System.Drawing.Point(498, 34);
            this.cmbJanr.Name = "cmbJanr";
            this.cmbJanr.Size = new System.Drawing.Size(170, 25);
            this.cmbJanr.SelectedIndexChanged += new System.EventHandler(this.Filter_Deyisdi);

            this.btnTxt.BackColor = Theme.AccentSoft;
            this.btnTxt.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTxt.FlatAppearance.BorderSize = 0;
            this.btnTxt.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTxt.Font = new System.Drawing.Font(Theme.MetnAilesi, 8.5F, System.Drawing.FontStyle.Bold);
            this.btnTxt.ForeColor = Theme.AccentDark;
            this.btnTxt.Location = new System.Drawing.Point(856, 30);
            this.btnTxt.Name = "btnTxt";
            this.btnTxt.Size = new System.Drawing.Size(120, 34);
            this.btnTxt.Text = "TXT kimi saxla";
            this.btnTxt.UseVisualStyleBackColor = false;
            this.btnTxt.Click += new System.EventHandler(this.btnTxt_Click);

            this.btnCap.BackColor = Theme.Primary;
            this.btnCap.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCap.FlatAppearance.BorderSize = 0;
            this.btnCap.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCap.Font = new System.Drawing.Font(Theme.MetnAilesi, 8.5F, System.Drawing.FontStyle.Bold);
            this.btnCap.ForeColor = System.Drawing.Color.White;
            this.btnCap.Location = new System.Drawing.Point(984, 30);
            this.btnCap.Name = "btnCap";
            this.btnCap.Size = new System.Drawing.Size(84, 34);
            this.btnCap.Text = "Çap et";
            this.btnCap.UseVisualStyleBackColor = false;
            this.btnCap.Click += new System.EventHandler(this.btnCap_Click);

            this.btnSifirla.BackColor = Theme.SoftGrayBg;
            this.btnSifirla.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSifirla.FlatAppearance.BorderSize = 0;
            this.btnSifirla.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSifirla.Font = new System.Drawing.Font(Theme.MetnAilesi, 8.5F, System.Drawing.FontStyle.Bold);
            this.btnSifirla.ForeColor = Theme.SoftGrayText;
            this.btnSifirla.Location = new System.Drawing.Point(1076, 30);
            this.btnSifirla.Name = "btnSifirla";
            this.btnSifirla.Size = new System.Drawing.Size(76, 34);
            this.btnSifirla.Text = "Sıfırla";
            this.btnSifirla.UseVisualStyleBackColor = false;
            this.btnSifirla.Click += new System.EventHandler(this.btnSifirla_Click);

            this.pnlFilter.Controls.Add(this.lblBas);
            this.pnlFilter.Controls.Add(this.dtpBas);
            this.pnlFilter.Controls.Add(this.lblSon);
            this.pnlFilter.Controls.Add(this.dtpSon);
            this.pnlFilter.Controls.Add(this.lblStatus);
            this.pnlFilter.Controls.Add(this.cmbStatus);
            this.pnlFilter.Controls.Add(this.lblJanr);
            this.pnlFilter.Controls.Add(this.cmbJanr);
            this.pnlFilter.Controls.Add(this.btnTxt);
            this.pnlFilter.Controls.Add(this.btnCap);
            this.pnlFilter.Controls.Add(this.btnSifirla);

            // ============================================================
            // STATİSTİKA KARTLARI (4 ədəd, 281x92)
            // ============================================================
            // 1 — Veriliş sayı
            this.pnlStat1.BackColor = Theme.Surface;
            this.pnlStat1.Location = new System.Drawing.Point(24, 166);
            this.pnlStat1.Name = "pnlStat1";
            this.pnlStat1.Size = new System.Drawing.Size(281, 92);
            this.pnlStat1.Paint += new System.Windows.Forms.PaintEventHandler(this.StatFon_Paint);
            this.lblStat1Title.AutoSize = true;
            this.lblStat1Title.BackColor = System.Drawing.Color.Transparent;
            this.lblStat1Title.Font = new System.Drawing.Font(Theme.MetnAilesi, 7.5F, System.Drawing.FontStyle.Bold);
            this.lblStat1Title.ForeColor = Theme.TextMuted;
            this.lblStat1Title.Location = new System.Drawing.Point(18, 13);
            this.lblStat1Title.Text = "VERİLİŞ SAYI";
            this.lblStat1Value.AutoSize = true;
            this.lblStat1Value.BackColor = System.Drawing.Color.Transparent;
            this.lblStat1Value.Font = new System.Drawing.Font(Theme.BasliqAilesi, 22F, System.Drawing.FontStyle.Bold);
            this.lblStat1Value.ForeColor = Theme.TextDark;
            this.lblStat1Value.Location = new System.Drawing.Point(16, 28);
            this.lblStat1Value.Text = "0";
            this.lblStat1Sub.AutoSize = true;
            this.lblStat1Sub.BackColor = System.Drawing.Color.Transparent;
            this.lblStat1Sub.Font = new System.Drawing.Font(Theme.MetnAilesi, 8F);
            this.lblStat1Sub.ForeColor = Theme.TextMuted;
            this.lblStat1Sub.Location = new System.Drawing.Point(18, 67);
            this.lblStat1Sub.Text = "Seçilmiş aralıqda";
            this.picStat1.BackColor = System.Drawing.Color.Transparent;
            this.picStat1.Location = new System.Drawing.Point(230, 35);
            this.picStat1.Size = new System.Drawing.Size(22, 22);
            this.picStat1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picStat1.TabStop = false;
            this.pnlStat1.Controls.Add(this.lblStat1Title);
            this.pnlStat1.Controls.Add(this.lblStat1Value);
            this.pnlStat1.Controls.Add(this.lblStat1Sub);
            this.pnlStat1.Controls.Add(this.picStat1);

            // 2 — Qaytarılan
            this.pnlStat2.BackColor = Theme.Surface;
            this.pnlStat2.Location = new System.Drawing.Point(321, 166);
            this.pnlStat2.Name = "pnlStat2";
            this.pnlStat2.Size = new System.Drawing.Size(281, 92);
            this.pnlStat2.Paint += new System.Windows.Forms.PaintEventHandler(this.StatFon_Paint);
            this.lblStat2Title.AutoSize = true;
            this.lblStat2Title.BackColor = System.Drawing.Color.Transparent;
            this.lblStat2Title.Font = new System.Drawing.Font(Theme.MetnAilesi, 7.5F, System.Drawing.FontStyle.Bold);
            this.lblStat2Title.ForeColor = Theme.TextMuted;
            this.lblStat2Title.Location = new System.Drawing.Point(18, 13);
            this.lblStat2Title.Text = "QAYTARILAN";
            this.lblStat2Value.AutoSize = true;
            this.lblStat2Value.BackColor = System.Drawing.Color.Transparent;
            this.lblStat2Value.Font = new System.Drawing.Font(Theme.BasliqAilesi, 22F, System.Drawing.FontStyle.Bold);
            this.lblStat2Value.ForeColor = Theme.TextDark;
            this.lblStat2Value.Location = new System.Drawing.Point(16, 28);
            this.lblStat2Value.Text = "0";
            this.lblStat2Sub.AutoSize = true;
            this.lblStat2Sub.BackColor = System.Drawing.Color.Transparent;
            this.lblStat2Sub.Font = new System.Drawing.Font(Theme.MetnAilesi, 8F);
            this.lblStat2Sub.ForeColor = Theme.TextMuted;
            this.lblStat2Sub.Location = new System.Drawing.Point(18, 67);
            this.lblStat2Sub.Text = "—";
            this.picStat2.BackColor = System.Drawing.Color.Transparent;
            this.picStat2.Location = new System.Drawing.Point(230, 35);
            this.picStat2.Size = new System.Drawing.Size(22, 22);
            this.picStat2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picStat2.TabStop = false;
            this.pnlStat2.Controls.Add(this.lblStat2Title);
            this.pnlStat2.Controls.Add(this.lblStat2Value);
            this.pnlStat2.Controls.Add(this.lblStat2Sub);
            this.pnlStat2.Controls.Add(this.picStat2);

            // 3 — Aktiv
            this.pnlStat3.BackColor = Theme.Surface;
            this.pnlStat3.Location = new System.Drawing.Point(618, 166);
            this.pnlStat3.Name = "pnlStat3";
            this.pnlStat3.Size = new System.Drawing.Size(281, 92);
            this.pnlStat3.Paint += new System.Windows.Forms.PaintEventHandler(this.StatFon_Paint);
            this.lblStat3Title.AutoSize = true;
            this.lblStat3Title.BackColor = System.Drawing.Color.Transparent;
            this.lblStat3Title.Font = new System.Drawing.Font(Theme.MetnAilesi, 7.5F, System.Drawing.FontStyle.Bold);
            this.lblStat3Title.ForeColor = Theme.TextMuted;
            this.lblStat3Title.Location = new System.Drawing.Point(18, 13);
            this.lblStat3Title.Text = "AKTİV (OXUCULARDA)";
            this.lblStat3Value.AutoSize = true;
            this.lblStat3Value.BackColor = System.Drawing.Color.Transparent;
            this.lblStat3Value.Font = new System.Drawing.Font(Theme.BasliqAilesi, 22F, System.Drawing.FontStyle.Bold);
            this.lblStat3Value.ForeColor = Theme.TextDark;
            this.lblStat3Value.Location = new System.Drawing.Point(16, 28);
            this.lblStat3Value.Text = "0";
            this.lblStat3Sub.AutoSize = true;
            this.lblStat3Sub.BackColor = System.Drawing.Color.Transparent;
            this.lblStat3Sub.Font = new System.Drawing.Font(Theme.MetnAilesi, 8F);
            this.lblStat3Sub.ForeColor = Theme.TextMuted;
            this.lblStat3Sub.Location = new System.Drawing.Point(18, 67);
            this.lblStat3Sub.Text = "Hələ qaytarılmayıb";
            this.picStat3.BackColor = System.Drawing.Color.Transparent;
            this.picStat3.Location = new System.Drawing.Point(230, 35);
            this.picStat3.Size = new System.Drawing.Size(22, 22);
            this.picStat3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picStat3.TabStop = false;
            this.pnlStat3.Controls.Add(this.lblStat3Title);
            this.pnlStat3.Controls.Add(this.lblStat3Value);
            this.pnlStat3.Controls.Add(this.lblStat3Sub);
            this.pnlStat3.Controls.Add(this.picStat3);

            // 4 — Gecikən
            this.pnlStat4.BackColor = Theme.Surface;
            this.pnlStat4.Location = new System.Drawing.Point(915, 166);
            this.pnlStat4.Name = "pnlStat4";
            this.pnlStat4.Size = new System.Drawing.Size(281, 92);
            this.pnlStat4.Paint += new System.Windows.Forms.PaintEventHandler(this.StatFon_Paint);
            this.lblStat4Title.AutoSize = true;
            this.lblStat4Title.BackColor = System.Drawing.Color.Transparent;
            this.lblStat4Title.Font = new System.Drawing.Font(Theme.MetnAilesi, 7.5F, System.Drawing.FontStyle.Bold);
            this.lblStat4Title.ForeColor = Theme.TextMuted;
            this.lblStat4Title.Location = new System.Drawing.Point(18, 13);
            this.lblStat4Title.Text = "GECİKƏN";
            this.lblStat4Value.AutoSize = true;
            this.lblStat4Value.BackColor = System.Drawing.Color.Transparent;
            this.lblStat4Value.Font = new System.Drawing.Font(Theme.BasliqAilesi, 22F, System.Drawing.FontStyle.Bold);
            this.lblStat4Value.ForeColor = Theme.TextDark;
            this.lblStat4Value.Location = new System.Drawing.Point(16, 28);
            this.lblStat4Value.Text = "0";
            this.lblStat4Sub.AutoSize = true;
            this.lblStat4Sub.BackColor = System.Drawing.Color.Transparent;
            this.lblStat4Sub.Font = new System.Drawing.Font(Theme.MetnAilesi, 8F);
            this.lblStat4Sub.ForeColor = Theme.TextMuted;
            this.lblStat4Sub.Location = new System.Drawing.Point(18, 67);
            this.lblStat4Sub.Text = "Diqqət tələb edir";
            this.picStat4.BackColor = System.Drawing.Color.Transparent;
            this.picStat4.Location = new System.Drawing.Point(230, 35);
            this.picStat4.Size = new System.Drawing.Size(22, 22);
            this.picStat4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picStat4.TabStop = false;
            this.pnlStat4.Controls.Add(this.lblStat4Title);
            this.pnlStat4.Controls.Add(this.lblStat4Value);
            this.pnlStat4.Controls.Add(this.lblStat4Sub);
            this.pnlStat4.Controls.Add(this.picStat4);

            // ============================================================
            // JANR DİAQRAHI KARTI
            // ============================================================
            this.pnlChart.BackColor = Theme.Surface;
            this.pnlChart.Location = new System.Drawing.Point(24, 274);
            this.pnlChart.Name = "pnlChart";
            this.pnlChart.Size = new System.Drawing.Size(584, 232);
            this.pnlChart.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlChart_Paint);

            this.lblChartTitle.AutoSize = true;
            this.lblChartTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblChartTitle.Font = new System.Drawing.Font(Theme.BasliqAilesi, 11.5F, System.Drawing.FontStyle.Bold);
            this.lblChartTitle.ForeColor = Theme.TextDark;
            this.lblChartTitle.Location = new System.Drawing.Point(18, 12);
            this.lblChartTitle.Name = "lblChartTitle";
            this.lblChartTitle.Text = "Janrlar üzrə verilişlər";

            this.lblChartAlt.AutoSize = true;
            this.lblChartAlt.BackColor = System.Drawing.Color.Transparent;
            this.lblChartAlt.Font = new System.Drawing.Font(Theme.MetnAilesi, 7.75F);
            this.lblChartAlt.ForeColor = Theme.TextMuted;
            this.lblChartAlt.Location = new System.Drawing.Point(18, 36);
            this.lblChartAlt.Name = "lblChartAlt";
            this.lblChartAlt.Text = "Süzgəcə uyğun verilişlərin janrlar üzrə bölgüsü (ədəd)";

            this.pnlChart.Controls.Add(this.lblChartTitle);
            this.pnlChart.Controls.Add(this.lblChartAlt);

            // ============================================================
            // TOP KİTABLAR KARTI
            // ============================================================
            this.pnlTop.BackColor = Theme.Surface;
            this.pnlTop.Location = new System.Drawing.Point(24, 518);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(584, 258);
            this.pnlTop.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlTop_Paint);

            this.lblTopTitle.AutoSize = true;
            this.lblTopTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblTopTitle.Font = new System.Drawing.Font(Theme.BasliqAilesi, 11.5F, System.Drawing.FontStyle.Bold);
            this.lblTopTitle.ForeColor = Theme.TextDark;
            this.lblTopTitle.Location = new System.Drawing.Point(18, 12);
            this.lblTopTitle.Name = "lblTopTitle";
            this.lblTopTitle.Text = "Ən çox verilən 5 kitab";

            this.lblTopAlt.AutoSize = true;
            this.lblTopAlt.BackColor = System.Drawing.Color.Transparent;
            this.lblTopAlt.Font = new System.Drawing.Font(Theme.MetnAilesi, 7.75F);
            this.lblTopAlt.ForeColor = Theme.TextMuted;
            this.lblTopAlt.Location = new System.Drawing.Point(18, 36);
            this.lblTopAlt.Name = "lblTopAlt";
            this.lblTopAlt.Text = "Süzgəcə uyğun veriliş sayına görə sıralama";

            this.pnlTop.Controls.Add(this.lblTopTitle);
            this.pnlTop.Controls.Add(this.lblTopAlt);

            // ============================================================
            // TOP OXUCULAR KARTI
            // ============================================================
            this.pnlReaders.BackColor = Theme.Surface;
            this.pnlReaders.Location = new System.Drawing.Point(624, 274);
            this.pnlReaders.Name = "pnlReaders";
            this.pnlReaders.Size = new System.Drawing.Size(572, 232);
            this.pnlReaders.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlReaders_Paint);

            this.lblReadersTitle.AutoSize = true;
            this.lblReadersTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblReadersTitle.Font = new System.Drawing.Font(Theme.BasliqAilesi, 11.5F, System.Drawing.FontStyle.Bold);
            this.lblReadersTitle.ForeColor = Theme.TextDark;
            this.lblReadersTitle.Location = new System.Drawing.Point(18, 12);
            this.lblReadersTitle.Name = "lblReadersTitle";
            this.lblReadersTitle.Text = "Ən aktiv 5 oxucu";

            this.lblReadersAlt.AutoSize = true;
            this.lblReadersAlt.BackColor = System.Drawing.Color.Transparent;
            this.lblReadersAlt.Font = new System.Drawing.Font(Theme.MetnAilesi, 7.75F);
            this.lblReadersAlt.ForeColor = Theme.TextMuted;
            this.lblReadersAlt.Location = new System.Drawing.Point(18, 36);
            this.lblReadersAlt.Name = "lblReadersAlt";
            this.lblReadersAlt.Text = "Süzgəcə uyğun götürdüyü kitab sayına görə";

            this.pnlReaders.Controls.Add(this.lblReadersTitle);
            this.pnlReaders.Controls.Add(this.lblReadersAlt);

            // ============================================================
            // CƏDVƏL KARTI
            // ============================================================
            this.pnlGridCard.BackColor = Theme.Surface;
            this.pnlGridCard.Location = new System.Drawing.Point(624, 518);
            this.pnlGridCard.Name = "pnlGridCard";
            this.pnlGridCard.Size = new System.Drawing.Size(572, 258);

            this.lblGridTitle.AutoSize = true;
            this.lblGridTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblGridTitle.Font = new System.Drawing.Font(Theme.BasliqAilesi, 11.5F, System.Drawing.FontStyle.Bold);
            this.lblGridTitle.ForeColor = Theme.TextDark;
            this.lblGridTitle.Location = new System.Drawing.Point(18, 12);
            this.lblGridTitle.Name = "lblGridTitle";
            this.lblGridTitle.Text = "Verilişlər cədvəli";

            this.lblGridAlt.BackColor = System.Drawing.Color.Transparent;
            this.lblGridAlt.Font = new System.Drawing.Font(Theme.MetnAilesi, 7.75F);
            this.lblGridAlt.ForeColor = Theme.TextMuted;
            this.lblGridAlt.Location = new System.Drawing.Point(18, 36);
            this.lblGridAlt.Name = "lblGridAlt";
            this.lblGridAlt.Size = new System.Drawing.Size(536, 15);
            this.lblGridAlt.Text = "Süzgəcə uyğun verilişlər";

            // Cədvəl
            basliqStill.BackColor = Theme.SageSoft;
            basliqStill.ForeColor = Theme.TextSoft;
            basliqStill.SelectionBackColor = Theme.SageSoft;
            basliqStill.SelectionForeColor = Theme.TextSoft;
            ortaBasliqStill.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            setirStill.Padding = new System.Windows.Forms.Padding(6, 0, 4, 0);
            ortaStill.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;

            this.dgvHesabat.AllowUserToAddRows = false;
            this.dgvHesabat.AllowUserToDeleteRows = false;
            this.dgvHesabat.AllowUserToResizeRows = false;
            this.dgvHesabat.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvHesabat.BackgroundColor = Theme.Surface;
            this.dgvHesabat.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvHesabat.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvHesabat.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvHesabat.ColumnHeadersDefaultCellStyle = basliqStill;
            this.dgvHesabat.ColumnHeadersHeight = 32;
            this.dgvHesabat.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvHesabat.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colHNomre, this.colHOxucu, this.colHKitab, this.colHVerilib, this.colHStatus });
            this.dgvHesabat.DefaultCellStyle = setirStill;
            this.dgvHesabat.GridColor = Theme.GridLine;
            this.dgvHesabat.Location = new System.Drawing.Point(16, 56);
            this.dgvHesabat.MultiSelect = false;
            this.dgvHesabat.Name = "dgvHesabat";
            this.dgvHesabat.ReadOnly = true;
            this.dgvHesabat.RowHeadersVisible = false;
            this.dgvHesabat.RowTemplate.Height = 30;
            this.dgvHesabat.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvHesabat.Size = new System.Drawing.Size(540, 188);
            this.dgvHesabat.TabIndex = 0;
            this.dgvHesabat.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvHesabat_CellFormatting);

            this.colHNomre.DefaultCellStyle = ortaStill;
            this.colHNomre.FillWeight = 78F;
            this.colHNomre.HeaderText = "Qəbz №";
            this.colHNomre.MinimumWidth = 78;
            this.colHNomre.Name = "colHNomre";
            this.colHNomre.ReadOnly = true;
            this.colHNomre.HeaderCell.Style = ortaBasliqStill;

            this.colHOxucu.FillWeight = 86F;
            this.colHOxucu.HeaderText = "Oxucu";
            this.colHOxucu.MinimumWidth = 70;
            this.colHOxucu.Name = "colHOxucu";
            this.colHOxucu.ReadOnly = true;

            this.colHKitab.FillWeight = 92F;
            this.colHKitab.HeaderText = "Kitab";
            this.colHKitab.MinimumWidth = 80;
            this.colHKitab.Name = "colHKitab";
            this.colHKitab.ReadOnly = true;

            this.colHVerilib.DefaultCellStyle = ortaStill;
            this.colHVerilib.FillWeight = 62F;
            this.colHVerilib.HeaderText = "Verilib";
            this.colHVerilib.MinimumWidth = 68;
            this.colHVerilib.Name = "colHVerilib";
            this.colHVerilib.ReadOnly = true;

            this.colHStatus.DefaultCellStyle = ortaStill;
            this.colHStatus.FillWeight = 120F;
            this.colHStatus.HeaderText = "Status";
            this.colHStatus.MinimumWidth = 132;
            this.colHStatus.Name = "colHStatus";
            this.colHStatus.ReadOnly = true;
            this.colHStatus.HeaderCell.Style = ortaBasliqStill;

            this.pnlGridCard.Controls.Add(this.lblGridTitle);
            this.pnlGridCard.Controls.Add(this.lblGridAlt);
            this.pnlGridCard.Controls.Add(this.dgvHesabat);

            // ============================================================
            // FORMA ƏLAVƏ ET
            // ============================================================
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.pnlFilter);
            this.Controls.Add(this.pnlStat1);
            this.Controls.Add(this.pnlStat2);
            this.Controls.Add(this.pnlStat3);
            this.Controls.Add(this.pnlStat4);
            this.Controls.Add(this.pnlChart);
            this.Controls.Add(this.pnlTop);
            this.Controls.Add(this.pnlReaders);
            this.Controls.Add(this.pnlGridCard);

            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlFilter.ResumeLayout(false);
            this.pnlFilter.PerformLayout();
            this.pnlStat1.ResumeLayout(false);
            this.pnlStat1.PerformLayout();
            this.pnlStat2.ResumeLayout(false);
            this.pnlStat2.PerformLayout();
            this.pnlStat3.ResumeLayout(false);
            this.pnlStat3.PerformLayout();
            this.pnlStat4.ResumeLayout(false);
            this.pnlStat4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picStat1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picStat2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picStat3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picStat4)).EndInit();
            this.pnlChart.ResumeLayout(false);
            this.pnlChart.PerformLayout();
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.pnlReaders.ResumeLayout(false);
            this.pnlReaders.PerformLayout();
            this.pnlGridCard.ResumeLayout(false);
            this.pnlGridCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHesabat)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblBasliq;
        private System.Windows.Forms.Label lblAltBasliq;
        private System.Windows.Forms.Button btnBagla;
        private System.Windows.Forms.Panel pnlFilter;
        private System.Windows.Forms.Label lblBas;
        private System.Windows.Forms.DateTimePicker dtpBas;
        private System.Windows.Forms.Label lblSon;
        private System.Windows.Forms.DateTimePicker dtpSon;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.ComboBox cmbStatus;
        private System.Windows.Forms.Label lblJanr;
        private System.Windows.Forms.ComboBox cmbJanr;
        private System.Windows.Forms.Button btnTxt;
        private System.Windows.Forms.Button btnCap;
        private System.Windows.Forms.Button btnSifirla;
        private System.Windows.Forms.Panel pnlStat1;
        private System.Windows.Forms.Label lblStat1Title;
        private System.Windows.Forms.Label lblStat1Value;
        private System.Windows.Forms.Label lblStat1Sub;
        private System.Windows.Forms.PictureBox picStat1;
        private System.Windows.Forms.Panel pnlStat2;
        private System.Windows.Forms.Label lblStat2Title;
        private System.Windows.Forms.Label lblStat2Value;
        private System.Windows.Forms.Label lblStat2Sub;
        private System.Windows.Forms.PictureBox picStat2;
        private System.Windows.Forms.Panel pnlStat3;
        private System.Windows.Forms.Label lblStat3Title;
        private System.Windows.Forms.Label lblStat3Value;
        private System.Windows.Forms.Label lblStat3Sub;
        private System.Windows.Forms.PictureBox picStat3;
        private System.Windows.Forms.Panel pnlStat4;
        private System.Windows.Forms.Label lblStat4Title;
        private System.Windows.Forms.Label lblStat4Value;
        private System.Windows.Forms.Label lblStat4Sub;
        private System.Windows.Forms.PictureBox picStat4;
        private System.Windows.Forms.Panel pnlChart;
        private System.Windows.Forms.Label lblChartTitle;
        private System.Windows.Forms.Label lblChartAlt;
        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblTopTitle;
        private System.Windows.Forms.Label lblTopAlt;
        private System.Windows.Forms.Panel pnlReaders;
        private System.Windows.Forms.Label lblReadersTitle;
        private System.Windows.Forms.Label lblReadersAlt;
        private System.Windows.Forms.Panel pnlGridCard;
        private System.Windows.Forms.Label lblGridTitle;
        private System.Windows.Forms.Label lblGridAlt;
        private System.Windows.Forms.DataGridView dgvHesabat;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHNomre;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHOxucu;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHKitab;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHVerilib;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHStatus;
    }
}
