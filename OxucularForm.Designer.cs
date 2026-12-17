namespace ElektronKitabxanaSistemi
{
    partial class OxucularForm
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

            // ---------- SOL: OXUCU FORMASI ----------
            this.pnlForm = new System.Windows.Forms.Panel();
            this.lblFormTitle = new System.Windows.Forms.Label();
            this.lblFormAlt = new System.Windows.Forms.Label();
            this.lblAd = new System.Windows.Forms.Label();
            this.txtAd = new System.Windows.Forms.TextBox();
            this.lblTelefon = new System.Windows.Forms.Label();
            this.txtTelefon = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblUnvan = new System.Windows.Forms.Label();
            this.txtUnvan = new System.Windows.Forms.TextBox();
            this.lblQeydiyyat = new System.Windows.Forms.Label();
            this.dtpQeydiyyat = new System.Windows.Forms.DateTimePicker();
            this.lblQeyd = new System.Windows.Forms.Label();
            this.txtQeyd = new System.Windows.Forms.TextBox();
            this.pnlInfo = new System.Windows.Forms.Panel();
            this.lblInfo = new System.Windows.Forms.Label();
            this.btnElave = new System.Windows.Forms.Button();
            this.btnYenile = new System.Windows.Forms.Button();
            this.btnSil = new System.Windows.Forms.Button();
            this.btnTemizle = new System.Windows.Forms.Button();

            // ---------- SAĞ: OXUCU SİYAHISI ----------
            this.pnlList = new System.Windows.Forms.Panel();
            this.txtAxtar = new System.Windows.Forms.TextBox();
            this.picAxtar = new System.Windows.Forms.PictureBox();
            this.btnSifirla = new System.Windows.Forms.Button();
            this.lblSay = new System.Windows.Forms.Label();
            this.dgvOxucular = new System.Windows.Forms.DataGridView();
            this.colBilet = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAd = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTelefon = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEmail = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colQeydiyyat = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAktiv = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCemi = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);

            this.pnlHeader.SuspendLayout();
            this.pnlForm.SuspendLayout();
            this.pnlInfo.SuspendLayout();
            this.pnlList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOxucular)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picAxtar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();

            // ============================================================
            // PƏNCƏRƏ
            // ============================================================
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = Theme.Bg;
            this.ClientSize = new System.Drawing.Size(1080, 700);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.KeyPreview = true;
            this.Name = "OxucularForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Oxucular — Elektron Kitabxana";
            this.Load += new System.EventHandler(this.OxucularForm_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.OxucularForm_KeyDown);

            // ============================================================
            // BAŞLIQ ZOLAĞI
            // ============================================================
            this.pnlHeader.BackColor = Theme.Surface;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1080, 64);
            this.pnlHeader.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlHeader_Paint);
            this.pnlHeader.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Basliq_MouseDown);

            this.lblBasliq.AutoSize = true;
            this.lblBasliq.BackColor = System.Drawing.Color.Transparent;
            this.lblBasliq.Font = new System.Drawing.Font(Theme.BasliqAilesi, 15F, System.Drawing.FontStyle.Bold);
            this.lblBasliq.ForeColor = Theme.TextDark;
            this.lblBasliq.Location = new System.Drawing.Point(26, 11);
            this.lblBasliq.Name = "lblBasliq";
            this.lblBasliq.Text = "Oxucular";
            this.lblBasliq.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Basliq_MouseDown);

            this.lblAltBasliq.AutoSize = true;
            this.lblAltBasliq.BackColor = System.Drawing.Color.Transparent;
            this.lblAltBasliq.Font = new System.Drawing.Font(Theme.MetnAilesi, 8.25F);
            this.lblAltBasliq.ForeColor = Theme.TextMuted;
            this.lblAltBasliq.Location = new System.Drawing.Point(28, 39);
            this.lblAltBasliq.Name = "lblAltBasliq";
            this.lblAltBasliq.Text = "Oxucu kartları: qeydiyyat, əlaqə məlumatları və kitab tarixçəsi";
            this.lblAltBasliq.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Basliq_MouseDown);

            this.btnBagla.BackColor = Theme.Surface;
            this.btnBagla.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBagla.FlatAppearance.BorderSize = 0;
            this.btnBagla.FlatAppearance.MouseDownBackColor = Theme.DangerSoft;
            this.btnBagla.FlatAppearance.MouseOverBackColor = Theme.DangerSoft;
            this.btnBagla.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBagla.Font = new System.Drawing.Font(Theme.MetnAilesi, 10.5F, System.Drawing.FontStyle.Bold);
            this.btnBagla.ForeColor = Theme.TextMuted;
            this.btnBagla.Location = new System.Drawing.Point(1026, 15);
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
            // SOL KART: OXUCU FORMASI
            // ============================================================
            this.pnlForm.BackColor = Theme.Surface;
            this.pnlForm.Location = new System.Drawing.Point(24, 78);
            this.pnlForm.Name = "pnlForm";
            this.pnlForm.Size = new System.Drawing.Size(372, 598);

            this.lblFormTitle.AutoSize = true;
            this.lblFormTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblFormTitle.Font = new System.Drawing.Font(Theme.BasliqAilesi, 11.5F, System.Drawing.FontStyle.Bold);
            this.lblFormTitle.ForeColor = Theme.TextDark;
            this.lblFormTitle.Location = new System.Drawing.Point(20, 14);
            this.lblFormTitle.Name = "lblFormTitle";
            this.lblFormTitle.Text = "Yeni oxucu";

            this.lblFormAlt.BackColor = System.Drawing.Color.Transparent;
            this.lblFormAlt.Font = new System.Drawing.Font(Theme.MetnAilesi, 7.75F);
            this.lblFormAlt.ForeColor = Theme.TextMuted;
            this.lblFormAlt.Location = new System.Drawing.Point(20, 40);
            this.lblFormAlt.Name = "lblFormAlt";
            this.lblFormAlt.Size = new System.Drawing.Size(332, 16);
            this.lblFormAlt.Text = "Oxucu bileti avtomatik təyin olunur: OX-0001, OX-0002 ...";

            // Ad
            this.lblAd.AutoSize = true;
            this.lblAd.BackColor = System.Drawing.Color.Transparent;
            this.lblAd.Font = new System.Drawing.Font(Theme.MetnAilesi, 8.25F, System.Drawing.FontStyle.Bold);
            this.lblAd.ForeColor = Theme.TextSoft;
            this.lblAd.Location = new System.Drawing.Point(20, 68);
            this.lblAd.Name = "lblAd";
            this.lblAd.Text = "Ad və soyad *";

            this.txtAd.BackColor = Theme.InputBg;
            this.txtAd.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAd.Font = new System.Drawing.Font(Theme.MetnAilesi, 10F);
            this.txtAd.ForeColor = Theme.TextDark;
            this.txtAd.Location = new System.Drawing.Point(20, 86);
            this.txtAd.MaxLength = 80;
            this.txtAd.Name = "txtAd";
            this.txtAd.Size = new System.Drawing.Size(332, 26);

            // Telefon
            this.lblTelefon.AutoSize = true;
            this.lblTelefon.BackColor = System.Drawing.Color.Transparent;
            this.lblTelefon.Font = new System.Drawing.Font(Theme.MetnAilesi, 8.25F, System.Drawing.FontStyle.Bold);
            this.lblTelefon.ForeColor = Theme.TextSoft;
            this.lblTelefon.Location = new System.Drawing.Point(20, 122);
            this.lblTelefon.Name = "lblTelefon";
            this.lblTelefon.Text = "Telefon *";

            this.txtTelefon.BackColor = Theme.InputBg;
            this.txtTelefon.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTelefon.Font = new System.Drawing.Font(Theme.MetnAilesi, 10F);
            this.txtTelefon.ForeColor = Theme.TextDark;
            this.txtTelefon.Location = new System.Drawing.Point(20, 140);
            this.txtTelefon.MaxLength = 30;
            this.txtTelefon.Name = "txtTelefon";
            this.txtTelefon.Size = new System.Drawing.Size(332, 26);

            // E-poçt
            this.lblEmail.AutoSize = true;
            this.lblEmail.BackColor = System.Drawing.Color.Transparent;
            this.lblEmail.Font = new System.Drawing.Font(Theme.MetnAilesi, 8.25F, System.Drawing.FontStyle.Bold);
            this.lblEmail.ForeColor = Theme.TextSoft;
            this.lblEmail.Location = new System.Drawing.Point(20, 176);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Text = "E-poçt";

            this.txtEmail.BackColor = Theme.InputBg;
            this.txtEmail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtEmail.Font = new System.Drawing.Font(Theme.MetnAilesi, 10F);
            this.txtEmail.ForeColor = Theme.TextDark;
            this.txtEmail.Location = new System.Drawing.Point(20, 194);
            this.txtEmail.MaxLength = 80;
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(332, 26);

            // Ünvan
            this.lblUnvan.AutoSize = true;
            this.lblUnvan.BackColor = System.Drawing.Color.Transparent;
            this.lblUnvan.Font = new System.Drawing.Font(Theme.MetnAilesi, 8.25F, System.Drawing.FontStyle.Bold);
            this.lblUnvan.ForeColor = Theme.TextSoft;
            this.lblUnvan.Location = new System.Drawing.Point(20, 230);
            this.lblUnvan.Name = "lblUnvan";
            this.lblUnvan.Text = "Ünvan";

            this.txtUnvan.BackColor = Theme.InputBg;
            this.txtUnvan.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtUnvan.Font = new System.Drawing.Font(Theme.MetnAilesi, 10F);
            this.txtUnvan.ForeColor = Theme.TextDark;
            this.txtUnvan.Location = new System.Drawing.Point(20, 248);
            this.txtUnvan.MaxLength = 160;
            this.txtUnvan.Name = "txtUnvan";
            this.txtUnvan.Size = new System.Drawing.Size(332, 26);

            // Qeydiyyat tarixi
            this.lblQeydiyyat.AutoSize = true;
            this.lblQeydiyyat.BackColor = System.Drawing.Color.Transparent;
            this.lblQeydiyyat.Font = new System.Drawing.Font(Theme.MetnAilesi, 8.25F, System.Drawing.FontStyle.Bold);
            this.lblQeydiyyat.ForeColor = Theme.TextSoft;
            this.lblQeydiyyat.Location = new System.Drawing.Point(20, 284);
            this.lblQeydiyyat.Name = "lblQeydiyyat";
            this.lblQeydiyyat.Text = "Qeydiyyat tarixi";

            this.dtpQeydiyyat.CalendarForeColor = Theme.TextDark;
            this.dtpQeydiyyat.CalendarTitleBackColor = Theme.PrimaryDark;
            this.dtpQeydiyyat.CalendarTitleForeColor = System.Drawing.Color.White;
            this.dtpQeydiyyat.CustomFormat = "dd.MM.yyyy";
            this.dtpQeydiyyat.Font = new System.Drawing.Font(Theme.MetnAilesi, 9.5F);
            this.dtpQeydiyyat.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpQeydiyyat.Location = new System.Drawing.Point(20, 302);
            this.dtpQeydiyyat.Name = "dtpQeydiyyat";
            this.dtpQeydiyyat.Size = new System.Drawing.Size(180, 24);

            // Qeyd
            this.lblQeyd.AutoSize = true;
            this.lblQeyd.BackColor = System.Drawing.Color.Transparent;
            this.lblQeyd.Font = new System.Drawing.Font(Theme.MetnAilesi, 8.25F, System.Drawing.FontStyle.Bold);
            this.lblQeyd.ForeColor = Theme.TextSoft;
            this.lblQeyd.Location = new System.Drawing.Point(20, 342);
            this.lblQeyd.Name = "lblQeyd";
            this.lblQeyd.Text = "Qeyd";

            this.txtQeyd.BackColor = Theme.InputBg;
            this.txtQeyd.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtQeyd.Font = new System.Drawing.Font(Theme.MetnAilesi, 9.5F);
            this.txtQeyd.ForeColor = Theme.TextDark;
            this.txtQeyd.Location = new System.Drawing.Point(20, 360);
            this.txtQeyd.MaxLength = 300;
            this.txtQeyd.Multiline = true;
            this.txtQeyd.Name = "txtQeyd";
            this.txtQeyd.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtQeyd.Size = new System.Drawing.Size(332, 62);

            // Qaydalar qutusu
            this.pnlInfo.BackColor = Theme.SageSoft;
            this.pnlInfo.Location = new System.Drawing.Point(20, 438);
            this.pnlInfo.Name = "pnlInfo";
            this.pnlInfo.Size = new System.Drawing.Size(332, 72);

            this.lblInfo.BackColor = System.Drawing.Color.Transparent;
            this.lblInfo.Font = new System.Drawing.Font(Theme.MetnAilesi, 7.75F);
            this.lblInfo.ForeColor = Theme.TextSoft;
            this.lblInfo.Location = new System.Drawing.Point(12, 10);
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.Size = new System.Drawing.Size(308, 52);
            this.lblInfo.Text = "Qeydiyyat tarixi oxucu biletində göstərilir. Veriliş tarixçəsi olan oxucu silinə bilməz — əvvəlcə bütün kitablar qaytarılmalıdır.";

            this.pnlInfo.Controls.Add(this.lblInfo);

            // Düymələr
            this.btnElave.BackColor = Theme.Primary;
            this.btnElave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnElave.FlatAppearance.BorderSize = 0;
            this.btnElave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnElave.Font = new System.Drawing.Font(Theme.MetnAilesi, 8.5F, System.Drawing.FontStyle.Bold);
            this.btnElave.ForeColor = System.Drawing.Color.White;
            this.btnElave.Location = new System.Drawing.Point(20, 530);
            this.btnElave.Name = "btnElave";
            this.btnElave.Size = new System.Drawing.Size(77, 38);
            this.btnElave.Text = "Əlavə et";
            this.btnElave.UseVisualStyleBackColor = false;
            this.btnElave.Click += new System.EventHandler(this.btnElave_Click);

            this.btnYenile.BackColor = Theme.BlueSoft;
            this.btnYenile.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnYenile.FlatAppearance.BorderSize = 0;
            this.btnYenile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnYenile.Font = new System.Drawing.Font(Theme.MetnAilesi, 8.5F, System.Drawing.FontStyle.Bold);
            this.btnYenile.ForeColor = Theme.BlueText;
            this.btnYenile.Location = new System.Drawing.Point(105, 530);
            this.btnYenile.Name = "btnYenile";
            this.btnYenile.Size = new System.Drawing.Size(77, 38);
            this.btnYenile.Text = "Yenilə";
            this.btnYenile.UseVisualStyleBackColor = false;
            this.btnYenile.Click += new System.EventHandler(this.btnYenile_Click);

            this.btnSil.BackColor = Theme.RedSoft;
            this.btnSil.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSil.FlatAppearance.BorderSize = 0;
            this.btnSil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSil.Font = new System.Drawing.Font(Theme.MetnAilesi, 8.5F, System.Drawing.FontStyle.Bold);
            this.btnSil.ForeColor = Theme.RedText;
            this.btnSil.Location = new System.Drawing.Point(190, 530);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(77, 38);
            this.btnSil.Text = "Sil";
            this.btnSil.UseVisualStyleBackColor = false;
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);

            this.btnTemizle.BackColor = Theme.SoftGrayBg;
            this.btnTemizle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTemizle.FlatAppearance.BorderSize = 0;
            this.btnTemizle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTemizle.Font = new System.Drawing.Font(Theme.MetnAilesi, 8.5F, System.Drawing.FontStyle.Bold);
            this.btnTemizle.ForeColor = Theme.SoftGrayText;
            this.btnTemizle.Location = new System.Drawing.Point(275, 530);
            this.btnTemizle.Name = "btnTemizle";
            this.btnTemizle.Size = new System.Drawing.Size(77, 38);
            this.btnTemizle.Text = "Təmizlə";
            this.btnTemizle.UseVisualStyleBackColor = false;
            this.btnTemizle.Click += new System.EventHandler(this.btnTemizle_Click);

            this.pnlForm.Controls.Add(this.lblFormTitle);
            this.pnlForm.Controls.Add(this.lblFormAlt);
            this.pnlForm.Controls.Add(this.lblAd);
            this.pnlForm.Controls.Add(this.txtAd);
            this.pnlForm.Controls.Add(this.lblTelefon);
            this.pnlForm.Controls.Add(this.txtTelefon);
            this.pnlForm.Controls.Add(this.lblEmail);
            this.pnlForm.Controls.Add(this.txtEmail);
            this.pnlForm.Controls.Add(this.lblUnvan);
            this.pnlForm.Controls.Add(this.txtUnvan);
            this.pnlForm.Controls.Add(this.lblQeydiyyat);
            this.pnlForm.Controls.Add(this.dtpQeydiyyat);
            this.pnlForm.Controls.Add(this.lblQeyd);
            this.pnlForm.Controls.Add(this.txtQeyd);
            this.pnlForm.Controls.Add(this.pnlInfo);
            this.pnlForm.Controls.Add(this.btnElave);
            this.pnlForm.Controls.Add(this.btnYenile);
            this.pnlForm.Controls.Add(this.btnSil);
            this.pnlForm.Controls.Add(this.btnTemizle);

            // ============================================================
            // SAĞ KART: OXUCU SİYAHISI
            // ============================================================
            this.pnlList.BackColor = Theme.Surface;
            this.pnlList.Location = new System.Drawing.Point(412, 78);
            this.pnlList.Name = "pnlList";
            this.pnlList.Size = new System.Drawing.Size(644, 598);

            this.txtAxtar.BackColor = Theme.InputBg;
            this.txtAxtar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAxtar.Font = new System.Drawing.Font(Theme.MetnAilesi, 9.5F);
            this.txtAxtar.ForeColor = Theme.TextDark;
            this.txtAxtar.Location = new System.Drawing.Point(18, 16);
            this.txtAxtar.Name = "txtAxtar";
            this.txtAxtar.PlaceholderText = "Ad, bilet, telefon və ya e-poçt ilə axtar...";
            this.txtAxtar.Size = new System.Drawing.Size(502, 25);
            this.txtAxtar.TextChanged += new System.EventHandler(this.txtAxtar_TextChanged);

            this.picAxtar.BackColor = Theme.InputBg;
            this.picAxtar.Location = new System.Drawing.Point(524, 21);
            this.picAxtar.Name = "picAxtar";
            this.picAxtar.Size = new System.Drawing.Size(16, 16);
            this.picAxtar.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picAxtar.TabStop = false;

            this.btnSifirla.BackColor = Theme.SoftGrayBg;
            this.btnSifirla.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSifirla.FlatAppearance.BorderSize = 0;
            this.btnSifirla.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSifirla.Font = new System.Drawing.Font(Theme.MetnAilesi, 8.25F, System.Drawing.FontStyle.Bold);
            this.btnSifirla.ForeColor = Theme.SoftGrayText;
            this.btnSifirla.Location = new System.Drawing.Point(554, 15);
            this.btnSifirla.Name = "btnSifirla";
            this.btnSifirla.Size = new System.Drawing.Size(72, 28);
            this.btnSifirla.Text = "Sıfırla";
            this.btnSifirla.UseVisualStyleBackColor = false;
            this.btnSifirla.Click += new System.EventHandler(this.btnSifirla_Click);

            this.lblSay.AutoSize = true;
            this.lblSay.BackColor = System.Drawing.Color.Transparent;
            this.lblSay.Font = new System.Drawing.Font(Theme.MetnAilesi, 8.25F);
            this.lblSay.ForeColor = Theme.TextMuted;
            this.lblSay.Location = new System.Drawing.Point(20, 54);
            this.lblSay.Name = "lblSay";
            this.lblSay.Text = "0 oxucu";

            // Cədvəl
            basliqStill.BackColor = Theme.SageSoft;
            basliqStill.ForeColor = Theme.TextSoft;
            basliqStill.SelectionBackColor = Theme.SageSoft;
            basliqStill.SelectionForeColor = Theme.TextSoft;
            ortaBasliqStill.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            setirStill.Padding = new System.Windows.Forms.Padding(8, 0, 4, 0);
            ortaStill.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;

            this.dgvOxucular.AllowUserToAddRows = false;
            this.dgvOxucular.AllowUserToDeleteRows = false;
            this.dgvOxucular.AllowUserToResizeRows = false;
            this.dgvOxucular.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvOxucular.BackgroundColor = Theme.Surface;
            this.dgvOxucular.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvOxucular.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvOxucular.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvOxucular.ColumnHeadersDefaultCellStyle = basliqStill;
            this.dgvOxucular.ColumnHeadersHeight = 38;
            this.dgvOxucular.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvOxucular.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colBilet, this.colAd, this.colTelefon, this.colEmail, this.colQeydiyyat, this.colAktiv, this.colCemi });
            this.dgvOxucular.DefaultCellStyle = setirStill;
            this.dgvOxucular.GridColor = Theme.GridLine;
            this.dgvOxucular.Location = new System.Drawing.Point(18, 80);
            this.dgvOxucular.MultiSelect = false;
            this.dgvOxucular.Name = "dgvOxucular";
            this.dgvOxucular.ReadOnly = true;
            this.dgvOxucular.RowHeadersVisible = false;
            this.dgvOxucular.RowTemplate.Height = 34;
            this.dgvOxucular.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvOxucular.Size = new System.Drawing.Size(608, 500);
            this.dgvOxucular.TabIndex = 0;
            this.dgvOxucular.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvOxucular_CellFormatting);
            this.dgvOxucular.SelectionChanged += new System.EventHandler(this.dgvOxucular_SelectionChanged);

            this.colBilet.DefaultCellStyle = ortaStill;
            this.colBilet.FillWeight = 62F;
            this.colBilet.HeaderText = "Bilet";
            this.colBilet.MinimumWidth = 60;
            this.colBilet.Name = "colBilet";
            this.colBilet.ReadOnly = true;

            this.colAd.FillWeight = 118F;
            this.colAd.HeaderText = "Ad və soyad";
            this.colAd.MinimumWidth = 80;
            this.colAd.Name = "colAd";
            this.colAd.ReadOnly = true;

            this.colTelefon.FillWeight = 94F;
            this.colTelefon.HeaderText = "Telefon";
            this.colTelefon.MinimumWidth = 70;
            this.colTelefon.Name = "colTelefon";
            this.colTelefon.ReadOnly = true;

            this.colEmail.FillWeight = 114F;
            this.colEmail.HeaderText = "E-poçt";
            this.colEmail.MinimumWidth = 70;
            this.colEmail.Name = "colEmail";
            this.colEmail.ReadOnly = true;

            this.colQeydiyyat.DefaultCellStyle = ortaStill;
            this.colQeydiyyat.FillWeight = 70F;
            this.colQeydiyyat.HeaderText = "Qeydiyyat";
            this.colQeydiyyat.MinimumWidth = 68;
            this.colQeydiyyat.Name = "colQeydiyyat";
            this.colQeydiyyat.ReadOnly = true;

            this.colAktiv.DefaultCellStyle = ortaStill;
            this.colAktiv.FillWeight = 64F;
            this.colAktiv.HeaderText = "Aktiv kitab";
            this.colAktiv.MinimumWidth = 62;
            this.colAktiv.Name = "colAktiv";
            this.colAktiv.ReadOnly = true;
            this.colAktiv.HeaderCell.Style = ortaBasliqStill;

            this.colCemi.DefaultCellStyle = ortaStill;
            this.colCemi.FillWeight = 60F;
            this.colCemi.HeaderText = "Cəmi veriliş";
            this.colCemi.MinimumWidth = 62;
            this.colCemi.Name = "colCemi";
            this.colCemi.ReadOnly = true;
            this.colCemi.HeaderCell.Style = ortaBasliqStill;

            this.pnlList.Controls.Add(this.picAxtar);
            this.pnlList.Controls.Add(this.txtAxtar);
            this.pnlList.Controls.Add(this.btnSifirla);
            this.pnlList.Controls.Add(this.lblSay);
            this.pnlList.Controls.Add(this.dgvOxucular);

            this.errorProvider1.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.errorProvider1.ContainerControl = this;

            // ============================================================
            // FORMA ƏLAVƏ ET
            // ============================================================
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.pnlForm);
            this.Controls.Add(this.pnlList);

            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlForm.ResumeLayout(false);
            this.pnlForm.PerformLayout();
            this.pnlInfo.ResumeLayout(false);
            this.pnlList.ResumeLayout(false);
            this.pnlList.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOxucular)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picAxtar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblBasliq;
        private System.Windows.Forms.Label lblAltBasliq;
        private System.Windows.Forms.Button btnBagla;
        private System.Windows.Forms.Panel pnlForm;
        private System.Windows.Forms.Label lblFormTitle;
        private System.Windows.Forms.Label lblFormAlt;
        private System.Windows.Forms.Label lblAd;
        private System.Windows.Forms.TextBox txtAd;
        private System.Windows.Forms.Label lblTelefon;
        private System.Windows.Forms.TextBox txtTelefon;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblUnvan;
        private System.Windows.Forms.TextBox txtUnvan;
        private System.Windows.Forms.Label lblQeydiyyat;
        private System.Windows.Forms.DateTimePicker dtpQeydiyyat;
        private System.Windows.Forms.Label lblQeyd;
        private System.Windows.Forms.TextBox txtQeyd;
        private System.Windows.Forms.Panel pnlInfo;
        private System.Windows.Forms.Label lblInfo;
        private System.Windows.Forms.Button btnElave;
        private System.Windows.Forms.Button btnYenile;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.Button btnTemizle;
        private System.Windows.Forms.Panel pnlList;
        private System.Windows.Forms.TextBox txtAxtar;
        private System.Windows.Forms.PictureBox picAxtar;
        private System.Windows.Forms.Button btnSifirla;
        private System.Windows.Forms.Label lblSay;
        private System.Windows.Forms.DataGridView dgvOxucular;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBilet;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAd;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTelefon;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEmail;
        private System.Windows.Forms.DataGridViewTextBoxColumn colQeydiyyat;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAktiv;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCemi;
        private System.Windows.Forms.ErrorProvider errorProvider1;
    }
}
