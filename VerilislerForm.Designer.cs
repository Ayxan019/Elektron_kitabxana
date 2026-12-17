namespace ElektronKitabxanaSistemi
{
    partial class VerilislerForm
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
            System.Windows.Forms.DataGridViewCellStyle basliqStill = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle setirStill = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle ortaStill = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle ortaBasliqStill = new System.Windows.Forms.DataGridViewCellStyle();

            // ---------- BAŞLIQ ----------
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblBasliq = new System.Windows.Forms.Label();
            this.lblAltBasliq = new System.Windows.Forms.Label();
            this.btnBagla = new System.Windows.Forms.Button();

            // ---------- SOL: VERİLİŞ FORMASI ----------
            this.pnlIssue = new System.Windows.Forms.Panel();
            this.lblIssueTitle = new System.Windows.Forms.Label();
            this.lblIssueAlt = new System.Windows.Forms.Label();
            this.lblOxucu = new System.Windows.Forms.Label();
            this.cmbOxucu = new System.Windows.Forms.ComboBox();
            this.lblKitab = new System.Windows.Forms.Label();
            this.cmbKitab = new System.Windows.Forms.ComboBox();
            this.pnlKitabInfo = new System.Windows.Forms.Panel();
            this.lblKitabInfo = new System.Windows.Forms.Label();
            this.lblVerilis = new System.Windows.Forms.Label();
            this.dtpVerilis = new System.Windows.Forms.DateTimePicker();
            this.lblGun = new System.Windows.Forms.Label();
            this.nudGun = new System.Windows.Forms.NumericUpDown();
            this.pnlQaytarma = new System.Windows.Forms.Panel();
            this.lblQaytarmaAlt = new System.Windows.Forms.Label();
            this.lblQaytarma = new System.Windows.Forms.Label();
            this.lblQeyd = new System.Windows.Forms.Label();
            this.txtQeyd = new System.Windows.Forms.TextBox();
            this.btnVer = new System.Windows.Forms.Button();
            this.lblVerilisNomre = new System.Windows.Forms.Label();
            this.pnlQeydQutusu = new System.Windows.Forms.Panel();
            this.lblTip = new System.Windows.Forms.Label();

            // ---------- SAĞ: VERİLİŞ JURNALI ----------
            this.pnlList = new System.Windows.Forms.Panel();
            this.txtAxtar = new System.Windows.Forms.TextBox();
            this.picAxtar = new System.Windows.Forms.PictureBox();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.btnSifirla = new System.Windows.Forms.Button();
            this.lblSay = new System.Windows.Forms.Label();
            this.dgvVerilisler = new System.Windows.Forms.DataGridView();
            this.colNomre = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colOxucu = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colKitab = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colVerilib = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colQaytarma = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnQebz = new System.Windows.Forms.Button();
            this.btnQaytar = new System.Windows.Forms.Button();
            this.lblSecim = new System.Windows.Forms.Label();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);

            this.pnlHeader.SuspendLayout();
            this.pnlIssue.SuspendLayout();
            this.pnlKitabInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudGun)).BeginInit();
            this.pnlQaytarma.SuspendLayout();
            this.pnlQeydQutusu.SuspendLayout();
            this.pnlList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVerilisler)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picAxtar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();

            // ============================================================
            // PƏNCƏRƏ
            // ============================================================
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = Theme.Bg;
            this.ClientSize = new System.Drawing.Size(1220, 740);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.KeyPreview = true;
            this.Name = "VerilislerForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Verilişlər — Elektron Kitabxana";
            this.Load += new System.EventHandler(this.VerilislerForm_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.VerilislerForm_KeyDown);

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
            this.lblBasliq.Text = "Verilişlər";
            this.lblBasliq.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Basliq_MouseDown);

            this.lblAltBasliq.AutoSize = true;
            this.lblAltBasliq.BackColor = System.Drawing.Color.Transparent;
            this.lblAltBasliq.Font = new System.Drawing.Font(Theme.MetnAilesi, 8.25F);
            this.lblAltBasliq.ForeColor = Theme.TextMuted;
            this.lblAltBasliq.Location = new System.Drawing.Point(28, 39);
            this.lblAltBasliq.Name = "lblAltBasliq";
            this.lblAltBasliq.Text = "Veriliş jurnalı: kitab ver, qaytarılmanı qeyd et, qəbzi çap et və ya saxla";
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
            // SOL KART: KİTAB VERİLİŞİ
            // ============================================================
            this.pnlIssue.BackColor = Theme.Surface;
            this.pnlIssue.Location = new System.Drawing.Point(24, 78);
            this.pnlIssue.Name = "pnlIssue";
            this.pnlIssue.Size = new System.Drawing.Size(392, 642);

            this.lblIssueTitle.AutoSize = true;
            this.lblIssueTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblIssueTitle.Font = new System.Drawing.Font(Theme.BasliqAilesi, 11.5F, System.Drawing.FontStyle.Bold);
            this.lblIssueTitle.ForeColor = Theme.TextDark;
            this.lblIssueTitle.Location = new System.Drawing.Point(20, 14);
            this.lblIssueTitle.Name = "lblIssueTitle";
            this.lblIssueTitle.Text = "Kitab verilişi";

            this.lblIssueAlt.AutoSize = true;
            this.lblIssueAlt.BackColor = System.Drawing.Color.Transparent;
            this.lblIssueAlt.Font = new System.Drawing.Font(Theme.MetnAilesi, 7.75F);
            this.lblIssueAlt.ForeColor = Theme.TextMuted;
            this.lblIssueAlt.Location = new System.Drawing.Point(20, 40);
            this.lblIssueAlt.Name = "lblIssueAlt";
            this.lblIssueAlt.Text = "Oxucunu və rəfdə olan kitabı seçin";

            this.lblOxucu.AutoSize = true;
            this.lblOxucu.BackColor = System.Drawing.Color.Transparent;
            this.lblOxucu.Font = new System.Drawing.Font(Theme.MetnAilesi, 8.25F, System.Drawing.FontStyle.Bold);
            this.lblOxucu.ForeColor = Theme.TextSoft;
            this.lblOxucu.Location = new System.Drawing.Point(20, 64);
            this.lblOxucu.Name = "lblOxucu";
            this.lblOxucu.Text = "Oxucu *";

            this.cmbOxucu.BackColor = Theme.InputBg;
            this.cmbOxucu.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbOxucu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbOxucu.Font = new System.Drawing.Font(Theme.MetnAilesi, 9.5F);
            this.cmbOxucu.ForeColor = Theme.TextDark;
            this.cmbOxucu.Location = new System.Drawing.Point(20, 82);
            this.cmbOxucu.Name = "cmbOxucu";
            this.cmbOxucu.Size = new System.Drawing.Size(352, 25);

            this.lblKitab.AutoSize = true;
            this.lblKitab.BackColor = System.Drawing.Color.Transparent;
            this.lblKitab.Font = new System.Drawing.Font(Theme.MetnAilesi, 8.25F, System.Drawing.FontStyle.Bold);
            this.lblKitab.ForeColor = Theme.TextSoft;
            this.lblKitab.Location = new System.Drawing.Point(20, 116);
            this.lblKitab.Name = "lblKitab";
            this.lblKitab.Text = "Kitab *  (yalnız rəfdə olanlar)";

            this.cmbKitab.BackColor = Theme.InputBg;
            this.cmbKitab.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbKitab.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbKitab.Font = new System.Drawing.Font(Theme.MetnAilesi, 9.5F);
            this.cmbKitab.ForeColor = Theme.TextDark;
            this.cmbKitab.Location = new System.Drawing.Point(20, 134);
            this.cmbKitab.Name = "cmbKitab";
            this.cmbKitab.Size = new System.Drawing.Size(352, 25);
            this.cmbKitab.SelectedIndexChanged += new System.EventHandler(this.cmbKitab_SelectedIndexChanged);

            // Kitab haqqında qutu
            this.pnlKitabInfo.BackColor = Theme.SageSoft;
            this.pnlKitabInfo.Location = new System.Drawing.Point(20, 168);
            this.pnlKitabInfo.Name = "pnlKitabInfo";
            this.pnlKitabInfo.Size = new System.Drawing.Size(352, 72);

            this.lblKitabInfo.BackColor = System.Drawing.Color.Transparent;
            this.lblKitabInfo.Font = new System.Drawing.Font(Theme.MetnAilesi, 7.75F);
            this.lblKitabInfo.ForeColor = Theme.TextSoft;
            this.lblKitabInfo.Location = new System.Drawing.Point(12, 8);
            this.lblKitabInfo.Name = "lblKitabInfo";
            this.lblKitabInfo.Size = new System.Drawing.Size(328, 56);
            this.lblKitabInfo.Text = "Kitab seçin — burada müəllif, janr və rəfdə qalan nüsxə sayı göstəriləcək.";

            this.pnlKitabInfo.Controls.Add(this.lblKitabInfo);

            // Veriliş tarixi və müddət
            this.lblVerilis.AutoSize = true;
            this.lblVerilis.BackColor = System.Drawing.Color.Transparent;
            this.lblVerilis.Font = new System.Drawing.Font(Theme.MetnAilesi, 8.25F, System.Drawing.FontStyle.Bold);
            this.lblVerilis.ForeColor = Theme.TextSoft;
            this.lblVerilis.Location = new System.Drawing.Point(20, 254);
            this.lblVerilis.Name = "lblVerilis";
            this.lblVerilis.Text = "Veriliş tarixi";

            this.dtpVerilis.CalendarForeColor = Theme.TextDark;
            this.dtpVerilis.CalendarTitleBackColor = Theme.PrimaryDark;
            this.dtpVerilis.CalendarTitleForeColor = System.Drawing.Color.White;
            this.dtpVerilis.CustomFormat = "dd.MM.yyyy";
            this.dtpVerilis.Font = new System.Drawing.Font(Theme.MetnAilesi, 9.5F);
            this.dtpVerilis.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpVerilis.Location = new System.Drawing.Point(20, 272);
            this.dtpVerilis.Name = "dtpVerilis";
            this.dtpVerilis.Size = new System.Drawing.Size(168, 24);
            this.dtpVerilis.ValueChanged += new System.EventHandler(this.Muddet_Deyisdi);

            this.lblGun.AutoSize = true;
            this.lblGun.BackColor = System.Drawing.Color.Transparent;
            this.lblGun.Font = new System.Drawing.Font(Theme.MetnAilesi, 8.25F, System.Drawing.FontStyle.Bold);
            this.lblGun.ForeColor = Theme.TextSoft;
            this.lblGun.Location = new System.Drawing.Point(206, 254);
            this.lblGun.Name = "lblGun";
            this.lblGun.Text = "Müddət (gün)";

            this.nudGun.BackColor = Theme.InputBg;
            this.nudGun.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.nudGun.Font = new System.Drawing.Font(Theme.MetnAilesi, 10F);
            this.nudGun.ForeColor = Theme.TextDark;
            this.nudGun.Location = new System.Drawing.Point(206, 272);
            this.nudGun.Maximum = new decimal(new int[] { 90, 0, 0, 0 });
            this.nudGun.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudGun.Name = "nudGun";
            this.nudGun.Size = new System.Drawing.Size(166, 25);
            this.nudGun.Value = new decimal(new int[] { 14, 0, 0, 0 });
            this.nudGun.ValueChanged += new System.EventHandler(this.Muddet_Deyisdi);

            // Hesablanmış qaytarma tarixi
            this.pnlQaytarma.BackColor = Theme.AccentSoft;
            this.pnlQaytarma.Location = new System.Drawing.Point(20, 314);
            this.pnlQaytarma.Name = "pnlQaytarma";
            this.pnlQaytarma.Size = new System.Drawing.Size(352, 54);

            this.lblQaytarmaAlt.BackColor = System.Drawing.Color.Transparent;
            this.lblQaytarmaAlt.Font = new System.Drawing.Font(Theme.MetnAilesi, 7F, System.Drawing.FontStyle.Bold);
            this.lblQaytarmaAlt.ForeColor = Theme.AccentDark;
            this.lblQaytarmaAlt.Location = new System.Drawing.Point(12, 6);
            this.lblQaytarmaAlt.Name = "lblQaytarmaAlt";
            this.lblQaytarmaAlt.Size = new System.Drawing.Size(328, 14);
            this.lblQaytarmaAlt.Text = "QAYTARMA TARİXİ  (son gün, saat 18:00-dək)";

            this.lblQaytarma.AutoEllipsis = true;
            this.lblQaytarma.BackColor = System.Drawing.Color.Transparent;
            this.lblQaytarma.Font = new System.Drawing.Font(Theme.BasliqAilesi, 10.5F, System.Drawing.FontStyle.Bold);
            this.lblQaytarma.ForeColor = Theme.AccentDark;
            this.lblQaytarma.Location = new System.Drawing.Point(12, 21);
            this.lblQaytarma.Name = "lblQaytarma";
            this.lblQaytarma.Size = new System.Drawing.Size(328, 26);
            this.lblQaytarma.Text = "—";

            this.pnlQaytarma.Controls.Add(this.lblQaytarmaAlt);
            this.pnlQaytarma.Controls.Add(this.lblQaytarma);

            // Qeyd
            this.lblQeyd.AutoSize = true;
            this.lblQeyd.BackColor = System.Drawing.Color.Transparent;
            this.lblQeyd.Font = new System.Drawing.Font(Theme.MetnAilesi, 8.25F, System.Drawing.FontStyle.Bold);
            this.lblQeyd.ForeColor = Theme.TextSoft;
            this.lblQeyd.Location = new System.Drawing.Point(20, 382);
            this.lblQeyd.Name = "lblQeyd";
            this.lblQeyd.Text = "Qeyd";

            this.txtQeyd.BackColor = Theme.InputBg;
            this.txtQeyd.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtQeyd.Font = new System.Drawing.Font(Theme.MetnAilesi, 9.5F);
            this.txtQeyd.ForeColor = Theme.TextDark;
            this.txtQeyd.Location = new System.Drawing.Point(20, 400);
            this.txtQeyd.MaxLength = 250;
            this.txtQeyd.Multiline = true;
            this.txtQeyd.Name = "txtQeyd";
            this.txtQeyd.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtQeyd.Size = new System.Drawing.Size(352, 52);

            // Ver düyməsi
            this.btnVer.BackColor = Theme.Primary;
            this.btnVer.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnVer.FlatAppearance.BorderSize = 0;
            this.btnVer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVer.Font = new System.Drawing.Font(Theme.MetnAilesi, 10F, System.Drawing.FontStyle.Bold);
            this.btnVer.ForeColor = System.Drawing.Color.White;
            this.btnVer.Location = new System.Drawing.Point(20, 468);
            this.btnVer.Name = "btnVer";
            this.btnVer.Size = new System.Drawing.Size(352, 44);
            this.btnVer.Text = "Kitabı ver";
            this.btnVer.UseVisualStyleBackColor = false;
            this.btnVer.Click += new System.EventHandler(this.btnVer_Click);

            this.lblVerilisNomre.BackColor = System.Drawing.Color.Transparent;
            this.lblVerilisNomre.Font = new System.Drawing.Font(Theme.MetnAilesi, 7.75F);
            this.lblVerilisNomre.ForeColor = Theme.TextMuted;
            this.lblVerilisNomre.Location = new System.Drawing.Point(20, 520);
            this.lblVerilisNomre.Name = "lblVerilisNomre";
            this.lblVerilisNomre.Size = new System.Drawing.Size(352, 16);
            this.lblVerilisNomre.Text = "Növbəti qəbz nömrəsi: —";
            this.lblVerilisNomre.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // Qaydalar qutusu
            this.pnlQeydQutusu.BackColor = Theme.SoftGrayBg;
            this.pnlQeydQutusu.Location = new System.Drawing.Point(20, 548);
            this.pnlQeydQutusu.Name = "pnlQeydQutusu";
            this.pnlQeydQutusu.Size = new System.Drawing.Size(352, 78);

            this.lblTip.BackColor = System.Drawing.Color.Transparent;
            this.lblTip.Font = new System.Drawing.Font(Theme.MetnAilesi, 7.75F);
            this.lblTip.ForeColor = Theme.SoftGrayText;
            this.lblTip.Location = new System.Drawing.Point(12, 8);
            this.lblTip.Name = "lblTip";
            this.lblTip.Size = new System.Drawing.Size(328, 62);
            this.lblTip.Text = "Kitab verilən kimi qəbz pəncərəsi açılır — oradan qəbzi çap edə və ya TXT faylı kimi saxlaya bilərsiniz. Qaytarma tarixi keçdikdə veriliş avtomatik «Gecikib» statusuna keçir.";

            this.pnlQeydQutusu.Controls.Add(this.lblTip);

            this.pnlIssue.Controls.Add(this.lblIssueTitle);
            this.pnlIssue.Controls.Add(this.lblIssueAlt);
            this.pnlIssue.Controls.Add(this.lblOxucu);
            this.pnlIssue.Controls.Add(this.cmbOxucu);
            this.pnlIssue.Controls.Add(this.lblKitab);
            this.pnlIssue.Controls.Add(this.cmbKitab);
            this.pnlIssue.Controls.Add(this.pnlKitabInfo);
            this.pnlIssue.Controls.Add(this.lblVerilis);
            this.pnlIssue.Controls.Add(this.dtpVerilis);
            this.pnlIssue.Controls.Add(this.lblGun);
            this.pnlIssue.Controls.Add(this.nudGun);
            this.pnlIssue.Controls.Add(this.pnlQaytarma);
            this.pnlIssue.Controls.Add(this.lblQeyd);
            this.pnlIssue.Controls.Add(this.txtQeyd);
            this.pnlIssue.Controls.Add(this.btnVer);
            this.pnlIssue.Controls.Add(this.lblVerilisNomre);
            this.pnlIssue.Controls.Add(this.pnlQeydQutusu);

            // ============================================================
            // SAĞ KART: VERİLİŞ JURNALI
            // ============================================================
            this.pnlList.BackColor = Theme.Surface;
            this.pnlList.Location = new System.Drawing.Point(432, 78);
            this.pnlList.Name = "pnlList";
            this.pnlList.Size = new System.Drawing.Size(764, 642);

            this.txtAxtar.BackColor = Theme.InputBg;
            this.txtAxtar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAxtar.Font = new System.Drawing.Font(Theme.MetnAilesi, 9.5F);
            this.txtAxtar.ForeColor = Theme.TextDark;
            this.txtAxtar.Location = new System.Drawing.Point(18, 16);
            this.txtAxtar.Name = "txtAxtar";
            this.txtAxtar.PlaceholderText = "Qəbz №, oxucu, bilet və ya kitab ilə axtar...";
            this.txtAxtar.Size = new System.Drawing.Size(296, 25);
            this.txtAxtar.TextChanged += new System.EventHandler(this.Filter_Deyisdi);

            this.picAxtar.BackColor = Theme.InputBg;
            this.picAxtar.Location = new System.Drawing.Point(318, 21);
            this.picAxtar.Name = "picAxtar";
            this.picAxtar.Size = new System.Drawing.Size(16, 16);
            this.picAxtar.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picAxtar.TabStop = false;

            this.cmbStatus.BackColor = Theme.InputBg;
            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbStatus.Font = new System.Drawing.Font(Theme.MetnAilesi, 9.5F);
            this.cmbStatus.ForeColor = Theme.TextDark;
            this.cmbStatus.Location = new System.Drawing.Point(346, 16);
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.Size = new System.Drawing.Size(164, 25);
            this.cmbStatus.SelectedIndexChanged += new System.EventHandler(this.Filter_Deyisdi);

            this.btnSifirla.BackColor = Theme.SoftGrayBg;
            this.btnSifirla.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSifirla.FlatAppearance.BorderSize = 0;
            this.btnSifirla.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSifirla.Font = new System.Drawing.Font(Theme.MetnAilesi, 8.25F, System.Drawing.FontStyle.Bold);
            this.btnSifirla.ForeColor = Theme.SoftGrayText;
            this.btnSifirla.Location = new System.Drawing.Point(666, 15);
            this.btnSifirla.Name = "btnSifirla";
            this.btnSifirla.Size = new System.Drawing.Size(80, 28);
            this.btnSifirla.Text = "Sıfırla";
            this.btnSifirla.UseVisualStyleBackColor = false;
            this.btnSifirla.Click += new System.EventHandler(this.btnSifirla_Click);

            this.lblSay.AutoSize = true;
            this.lblSay.BackColor = System.Drawing.Color.Transparent;
            this.lblSay.Font = new System.Drawing.Font(Theme.MetnAilesi, 8.25F);
            this.lblSay.ForeColor = Theme.TextMuted;
            this.lblSay.Location = new System.Drawing.Point(20, 54);
            this.lblSay.Name = "lblSay";
            this.lblSay.Text = "0 veriliş";

            // Cədvəl
            basliqStill.BackColor = Theme.SageSoft;
            basliqStill.ForeColor = Theme.TextSoft;
            basliqStill.SelectionBackColor = Theme.SageSoft;
            basliqStill.SelectionForeColor = Theme.TextSoft;
            ortaBasliqStill.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            setirStill.Padding = new System.Windows.Forms.Padding(8, 0, 4, 0);
            ortaStill.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;

            this.dgvVerilisler.AllowUserToAddRows = false;
            this.dgvVerilisler.AllowUserToDeleteRows = false;
            this.dgvVerilisler.AllowUserToResizeRows = false;
            this.dgvVerilisler.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvVerilisler.BackgroundColor = Theme.Surface;
            this.dgvVerilisler.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvVerilisler.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvVerilisler.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvVerilisler.ColumnHeadersDefaultCellStyle = basliqStill;
            this.dgvVerilisler.ColumnHeadersHeight = 36;
            this.dgvVerilisler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvVerilisler.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colNomre, this.colOxucu, this.colKitab, this.colVerilib, this.colQaytarma, this.colStatus });
            this.dgvVerilisler.DefaultCellStyle = setirStill;
            this.dgvVerilisler.GridColor = Theme.GridLine;
            this.dgvVerilisler.Location = new System.Drawing.Point(18, 82);
            this.dgvVerilisler.MultiSelect = false;
            this.dgvVerilisler.Name = "dgvVerilisler";
            this.dgvVerilisler.ReadOnly = true;
            this.dgvVerilisler.RowHeadersVisible = false;
            this.dgvVerilisler.RowTemplate.Height = 34;
            this.dgvVerilisler.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvVerilisler.Size = new System.Drawing.Size(728, 494);
            this.dgvVerilisler.TabIndex = 0;
            this.dgvVerilisler.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvVerilisler_CellDoubleClick);
            this.dgvVerilisler.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvVerilisler_CellFormatting);
            this.dgvVerilisler.SelectionChanged += new System.EventHandler(this.dgvVerilisler_SelectionChanged);

            this.colNomre.DefaultCellStyle = ortaStill;
            this.colNomre.FillWeight = 86F;
            this.colNomre.HeaderText = "Qəbz №";
            this.colNomre.MinimumWidth = 86;
            this.colNomre.Name = "colNomre";
            this.colNomre.ReadOnly = true;
            this.colNomre.HeaderCell.Style = ortaBasliqStill;

            this.colOxucu.FillWeight = 118F;
            this.colOxucu.HeaderText = "Oxucu";
            this.colOxucu.MinimumWidth = 80;
            this.colOxucu.Name = "colOxucu";
            this.colOxucu.ReadOnly = true;

            this.colKitab.FillWeight = 150F;
            this.colKitab.HeaderText = "Kitab";
            this.colKitab.MinimumWidth = 90;
            this.colKitab.Name = "colKitab";
            this.colKitab.ReadOnly = true;

            this.colVerilib.DefaultCellStyle = ortaStill;
            this.colVerilib.FillWeight = 72F;
            this.colVerilib.HeaderText = "Verilib";
            this.colVerilib.MinimumWidth = 74;
            this.colVerilib.Name = "colVerilib";
            this.colVerilib.ReadOnly = true;

            this.colQaytarma.DefaultCellStyle = ortaStill;
            this.colQaytarma.FillWeight = 78F;
            this.colQaytarma.HeaderText = "Qaytarma";
            this.colQaytarma.MinimumWidth = 78;
            this.colQaytarma.Name = "colQaytarma";
            this.colQaytarma.ReadOnly = true;

            this.colStatus.DefaultCellStyle = ortaStill;
            this.colStatus.FillWeight = 112F;
            this.colStatus.HeaderText = "Status";
            this.colStatus.MinimumWidth = 92;
            this.colStatus.Name = "colStatus";
            this.colStatus.ReadOnly = true;
            this.colStatus.HeaderCell.Style = ortaBasliqStill;

            // Jurnal düymələri
            this.btnQebz.BackColor = Theme.AccentSoft;
            this.btnQebz.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnQebz.FlatAppearance.BorderSize = 0;
            this.btnQebz.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQebz.Font = new System.Drawing.Font(Theme.MetnAilesi, 9.5F, System.Drawing.FontStyle.Bold);
            this.btnQebz.ForeColor = Theme.AccentDark;
            this.btnQebz.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnQebz.Location = new System.Drawing.Point(18, 588);
            this.btnQebz.Name = "btnQebz";
            this.btnQebz.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnQebz.Size = new System.Drawing.Size(144, 38);
            this.btnQebz.Text = "Qəbz / çap";
            this.btnQebz.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnQebz.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnQebz.UseVisualStyleBackColor = false;
            this.btnQebz.Click += new System.EventHandler(this.btnQebz_Click);

            this.btnQaytar.BackColor = Theme.PrimarySoft;
            this.btnQaytar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnQaytar.FlatAppearance.BorderSize = 0;
            this.btnQaytar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQaytar.Font = new System.Drawing.Font(Theme.MetnAilesi, 9.5F, System.Drawing.FontStyle.Bold);
            this.btnQaytar.ForeColor = Theme.PrimaryText;
            this.btnQaytar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnQaytar.Location = new System.Drawing.Point(172, 588);
            this.btnQaytar.Name = "btnQaytar";
            this.btnQaytar.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnQaytar.Size = new System.Drawing.Size(144, 38);
            this.btnQaytar.Text = "Qaytar";
            this.btnQaytar.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnQaytar.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnQaytar.UseVisualStyleBackColor = false;
            this.btnQaytar.Click += new System.EventHandler(this.btnQaytar_Click);

            this.lblSecim.BackColor = System.Drawing.Color.Transparent;
            this.lblSecim.Font = new System.Drawing.Font(Theme.MetnAilesi, 7.75F);
            this.lblSecim.ForeColor = Theme.TextMuted;
            this.lblSecim.Location = new System.Drawing.Point(330, 600);
            this.lblSecim.Name = "lblSecim";
            this.lblSecim.Size = new System.Drawing.Size(416, 16);
            this.lblSecim.Text = "Qaytarmaq üçün aktiv verilişi seçin  ·  qəbz üçün sətirə iki dəfə klikləyin";
            this.lblSecim.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            this.pnlList.Controls.Add(this.picAxtar);
            this.pnlList.Controls.Add(this.txtAxtar);
            this.pnlList.Controls.Add(this.cmbStatus);
            this.pnlList.Controls.Add(this.btnSifirla);
            this.pnlList.Controls.Add(this.lblSay);
            this.pnlList.Controls.Add(this.dgvVerilisler);
            this.pnlList.Controls.Add(this.btnQebz);
            this.pnlList.Controls.Add(this.btnQaytar);
            this.pnlList.Controls.Add(this.lblSecim);

            this.errorProvider1.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.errorProvider1.ContainerControl = this;

            // ============================================================
            // FORMA ƏLAVƏ ET
            // ============================================================
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.pnlIssue);
            this.Controls.Add(this.pnlList);

            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlIssue.ResumeLayout(false);
            this.pnlIssue.PerformLayout();
            this.pnlKitabInfo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.nudGun)).EndInit();
            this.pnlQaytarma.ResumeLayout(false);
            this.pnlQeydQutusu.ResumeLayout(false);
            this.pnlList.ResumeLayout(false);
            this.pnlList.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVerilisler)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picAxtar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblBasliq;
        private System.Windows.Forms.Label lblAltBasliq;
        private System.Windows.Forms.Button btnBagla;
        private System.Windows.Forms.Panel pnlIssue;
        private System.Windows.Forms.Label lblIssueTitle;
        private System.Windows.Forms.Label lblIssueAlt;
        private System.Windows.Forms.Label lblOxucu;
        private System.Windows.Forms.ComboBox cmbOxucu;
        private System.Windows.Forms.Label lblKitab;
        private System.Windows.Forms.ComboBox cmbKitab;
        private System.Windows.Forms.Panel pnlKitabInfo;
        private System.Windows.Forms.Label lblKitabInfo;
        private System.Windows.Forms.Label lblVerilis;
        private System.Windows.Forms.DateTimePicker dtpVerilis;
        private System.Windows.Forms.Label lblGun;
        private System.Windows.Forms.NumericUpDown nudGun;
        private System.Windows.Forms.Panel pnlQaytarma;
        private System.Windows.Forms.Label lblQaytarmaAlt;
        private System.Windows.Forms.Label lblQaytarma;
        private System.Windows.Forms.Label lblQeyd;
        private System.Windows.Forms.TextBox txtQeyd;
        private System.Windows.Forms.Button btnVer;
        private System.Windows.Forms.Label lblVerilisNomre;
        private System.Windows.Forms.Panel pnlQeydQutusu;
        private System.Windows.Forms.Label lblTip;
        private System.Windows.Forms.Panel pnlList;
        private System.Windows.Forms.TextBox txtAxtar;
        private System.Windows.Forms.PictureBox picAxtar;
        private System.Windows.Forms.ComboBox cmbStatus;
        private System.Windows.Forms.Button btnSifirla;
        private System.Windows.Forms.Label lblSay;
        private System.Windows.Forms.DataGridView dgvVerilisler;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNomre;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOxucu;
        private System.Windows.Forms.DataGridViewTextBoxColumn colKitab;
        private System.Windows.Forms.DataGridViewTextBoxColumn colVerilib;
        private System.Windows.Forms.DataGridViewTextBoxColumn colQaytarma;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
        private System.Windows.Forms.Button btnQebz;
        private System.Windows.Forms.Button btnQaytar;
        private System.Windows.Forms.Label lblSecim;
        private System.Windows.Forms.ErrorProvider errorProvider1;
    }
}
