namespace ElektronKitabxanaSistemi
{
    partial class KitablarForm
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

            // ---------- SOL: KİTAB FORMASI ----------
            this.pnlForm = new System.Windows.Forms.Panel();
            this.lblFormTitle = new System.Windows.Forms.Label();
            this.picQablaq = new System.Windows.Forms.PictureBox();
            this.lblQablaq = new System.Windows.Forms.Label();
            this.lblQablaqAlt = new System.Windows.Forms.Label();
            this.btnQablaqSec = new System.Windows.Forms.Button();
            this.btnQablaqSil = new System.Windows.Forms.Button();
            this.lblAd = new System.Windows.Forms.Label();
            this.txtAd = new System.Windows.Forms.TextBox();
            this.lblMuellif = new System.Windows.Forms.Label();
            this.txtMuellif = new System.Windows.Forms.TextBox();
            this.lblJanr = new System.Windows.Forms.Label();
            this.cmbJanr = new System.Windows.Forms.ComboBox();
            this.lblIl = new System.Windows.Forms.Label();
            this.nudIl = new System.Windows.Forms.NumericUpDown();
            this.lblSehife = new System.Windows.Forms.Label();
            this.nudSehife = new System.Windows.Forms.NumericUpDown();
            this.lblNusxe = new System.Windows.Forms.Label();
            this.nudNusxe = new System.Windows.Forms.NumericUpDown();
            this.lblTesvir = new System.Windows.Forms.Label();
            this.txtTesvir = new System.Windows.Forms.TextBox();
            this.lblEkitab = new System.Windows.Forms.Label();
            this.lblEkitabVeziyyet = new System.Windows.Forms.Label();
            this.btnFaylSec = new System.Windows.Forms.Button();
            this.btnFaylAc = new System.Windows.Forms.Button();
            this.btnFaylSil = new System.Windows.Forms.Button();
            this.btnElave = new System.Windows.Forms.Button();
            this.btnYenile = new System.Windows.Forms.Button();
            this.btnSil = new System.Windows.Forms.Button();
            this.btnTemizle = new System.Windows.Forms.Button();

            // ---------- SAĞ: KİTAB SİYAHISI ----------
            this.pnlList = new System.Windows.Forms.Panel();
            this.txtAxtar = new System.Windows.Forms.TextBox();
            this.picAxtar = new System.Windows.Forms.PictureBox();
            this.cmbFilter = new System.Windows.Forms.ComboBox();
            this.chkMovcud = new System.Windows.Forms.CheckBox();
            this.lblSay = new System.Windows.Forms.Label();
            this.btnSifirla = new System.Windows.Forms.Button();
            this.dgvKitablar = new System.Windows.Forms.DataGridView();
            this.colKod = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAd = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMuellif = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colJanr = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colIl = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSehife = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNusxe = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMovcud = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEkitab = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);

            this.pnlHeader.SuspendLayout();
            this.pnlForm.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picQablaq)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudIl)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudSehife)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudNusxe)).BeginInit();
            this.pnlList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKitablar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picAxtar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();

            // ============================================================
            // PƏNCƏRƏ
            // ============================================================
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = Theme.Bg;
            this.ClientSize = new System.Drawing.Size(1180, 740);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.KeyPreview = true;
            this.Name = "KitablarForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Kitablar — Elektron Kitabxana";
            this.Load += new System.EventHandler(this.KitablarForm_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.KitablarForm_KeyDown);

            // ============================================================
            // BAŞLIQ ZOLAĞI
            // ============================================================
            this.pnlHeader.BackColor = Theme.Surface;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1180, 64);
            this.pnlHeader.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlHeader_Paint);
            this.pnlHeader.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Basliq_MouseDown);

            this.lblBasliq.AutoSize = true;
            this.lblBasliq.BackColor = System.Drawing.Color.Transparent;
            this.lblBasliq.Font = new System.Drawing.Font(Theme.BasliqAilesi, 15F, System.Drawing.FontStyle.Bold);
            this.lblBasliq.ForeColor = Theme.TextDark;
            this.lblBasliq.Location = new System.Drawing.Point(26, 11);
            this.lblBasliq.Name = "lblBasliq";
            this.lblBasliq.Text = "Kitablar";
            this.lblBasliq.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Basliq_MouseDown);

            this.lblAltBasliq.AutoSize = true;
            this.lblAltBasliq.BackColor = System.Drawing.Color.Transparent;
            this.lblAltBasliq.Font = new System.Drawing.Font(Theme.MetnAilesi, 8.25F);
            this.lblAltBasliq.ForeColor = Theme.TextMuted;
            this.lblAltBasliq.Location = new System.Drawing.Point(28, 39);
            this.lblAltBasliq.Name = "lblAltBasliq";
            this.lblAltBasliq.Text = "Kataloq: kitab əlavə edin, redaktə edin, qablaq və elektron nüsxə bağlayın";
            this.lblAltBasliq.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Basliq_MouseDown);

            this.btnBagla.BackColor = Theme.Surface;
            this.btnBagla.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBagla.FlatAppearance.BorderSize = 0;
            this.btnBagla.FlatAppearance.MouseDownBackColor = Theme.DangerSoft;
            this.btnBagla.FlatAppearance.MouseOverBackColor = Theme.DangerSoft;
            this.btnBagla.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBagla.Font = new System.Drawing.Font(Theme.MetnAilesi, 10.5F, System.Drawing.FontStyle.Bold);
            this.btnBagla.ForeColor = Theme.TextMuted;
            this.btnBagla.Location = new System.Drawing.Point(1126, 15);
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
            // SOL KART: KİTAB FORMASI
            // ============================================================
            this.pnlForm.BackColor = Theme.Surface;
            this.pnlForm.Location = new System.Drawing.Point(24, 78);
            this.pnlForm.Name = "pnlForm";
            this.pnlForm.Size = new System.Drawing.Size(392, 642);

            this.lblFormTitle.AutoSize = true;
            this.lblFormTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblFormTitle.Font = new System.Drawing.Font(Theme.BasliqAilesi, 11.5F, System.Drawing.FontStyle.Bold);
            this.lblFormTitle.ForeColor = Theme.TextDark;
            this.lblFormTitle.Location = new System.Drawing.Point(20, 14);
            this.lblFormTitle.Name = "lblFormTitle";
            this.lblFormTitle.Text = "Yeni kitab";

            // Qablaq önizləməsi
            this.picQablaq.BackColor = Theme.InputBg;
            this.picQablaq.Location = new System.Drawing.Point(20, 66);
            this.picQablaq.Name = "picQablaq";
            this.picQablaq.Size = new System.Drawing.Size(92, 128);
            this.picQablaq.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picQablaq.TabStop = false;
            this.picQablaq.Paint += new System.Windows.Forms.PaintEventHandler(this.picQablaq_Paint);

            this.lblQablaq.AutoSize = true;
            this.lblQablaq.BackColor = System.Drawing.Color.Transparent;
            this.lblQablaq.Font = new System.Drawing.Font(Theme.MetnAilesi, 8.5F, System.Drawing.FontStyle.Bold);
            this.lblQablaq.ForeColor = Theme.TextSoft;
            this.lblQablaq.Location = new System.Drawing.Point(124, 64);
            this.lblQablaq.Name = "lblQablaq";
            this.lblQablaq.Text = "Üz qabığı";

            this.lblQablaqAlt.BackColor = System.Drawing.Color.Transparent;
            this.lblQablaqAlt.Font = new System.Drawing.Font(Theme.MetnAilesi, 7.75F);
            this.lblQablaqAlt.ForeColor = Theme.TextMuted;
            this.lblQablaqAlt.Location = new System.Drawing.Point(124, 83);
            this.lblQablaqAlt.Name = "lblQablaqAlt";
            this.lblQablaqAlt.Size = new System.Drawing.Size(248, 50);
            this.lblQablaqAlt.Text = "Fayl seçilməyibsə, janra uyğun avtomatik qablaq çəkilir. Şəkil ölçüsü maks. 2 MB (PNG, JPG).";

            this.btnQablaqSec.BackColor = Theme.PrimarySoft;
            this.btnQablaqSec.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnQablaqSec.FlatAppearance.BorderSize = 0;
            this.btnQablaqSec.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQablaqSec.Font = new System.Drawing.Font(Theme.MetnAilesi, 8.25F, System.Drawing.FontStyle.Bold);
            this.btnQablaqSec.ForeColor = Theme.PrimaryText;
            this.btnQablaqSec.Location = new System.Drawing.Point(124, 142);
            this.btnQablaqSec.Name = "btnQablaqSec";
            this.btnQablaqSec.Size = new System.Drawing.Size(114, 32);
            this.btnQablaqSec.Text = "Qablaq seç";
            this.btnQablaqSec.UseVisualStyleBackColor = false;
            this.btnQablaqSec.Click += new System.EventHandler(this.btnQablaqSec_Click);

            this.btnQablaqSil.BackColor = Theme.RedSoft;
            this.btnQablaqSil.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnQablaqSil.FlatAppearance.BorderSize = 0;
            this.btnQablaqSil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQablaqSil.Font = new System.Drawing.Font(Theme.MetnAilesi, 8.25F, System.Drawing.FontStyle.Bold);
            this.btnQablaqSil.ForeColor = Theme.RedText;
            this.btnQablaqSil.Location = new System.Drawing.Point(246, 142);
            this.btnQablaqSil.Name = "btnQablaqSil";
            this.btnQablaqSil.Size = new System.Drawing.Size(126, 32);
            this.btnQablaqSil.Text = "Qablağı sil";
            this.btnQablaqSil.UseVisualStyleBackColor = false;
            this.btnQablaqSil.Click += new System.EventHandler(this.btnQablaqSil_Click);

            // Ad
            this.lblAd.AutoSize = true;
            this.lblAd.BackColor = System.Drawing.Color.Transparent;
            this.lblAd.Font = new System.Drawing.Font(Theme.MetnAilesi, 8.25F, System.Drawing.FontStyle.Bold);
            this.lblAd.ForeColor = Theme.TextSoft;
            this.lblAd.Location = new System.Drawing.Point(20, 206);
            this.lblAd.Name = "lblAd";
            this.lblAd.Text = "Kitabın adı *";

            this.txtAd.BackColor = Theme.InputBg;
            this.txtAd.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAd.Font = new System.Drawing.Font(Theme.MetnAilesi, 10F);
            this.txtAd.ForeColor = Theme.TextDark;
            this.txtAd.Location = new System.Drawing.Point(20, 224);
            this.txtAd.MaxLength = 120;
            this.txtAd.Name = "txtAd";
            this.txtAd.Size = new System.Drawing.Size(352, 26);
            this.txtAd.TextChanged += new System.EventHandler(this.QablaqMelumat_Deyisdi);

            // Müəllif
            this.lblMuellif.AutoSize = true;
            this.lblMuellif.BackColor = System.Drawing.Color.Transparent;
            this.lblMuellif.Font = new System.Drawing.Font(Theme.MetnAilesi, 8.25F, System.Drawing.FontStyle.Bold);
            this.lblMuellif.ForeColor = Theme.TextSoft;
            this.lblMuellif.Location = new System.Drawing.Point(20, 260);
            this.lblMuellif.Name = "lblMuellif";
            this.lblMuellif.Text = "Müəllif *";

            this.txtMuellif.BackColor = Theme.InputBg;
            this.txtMuellif.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMuellif.Font = new System.Drawing.Font(Theme.MetnAilesi, 10F);
            this.txtMuellif.ForeColor = Theme.TextDark;
            this.txtMuellif.Location = new System.Drawing.Point(20, 278);
            this.txtMuellif.MaxLength = 100;
            this.txtMuellif.Name = "txtMuellif";
            this.txtMuellif.Size = new System.Drawing.Size(352, 26);
            this.txtMuellif.TextChanged += new System.EventHandler(this.QablaqMelumat_Deyisdi);

            // Janr
            this.lblJanr.AutoSize = true;
            this.lblJanr.BackColor = System.Drawing.Color.Transparent;
            this.lblJanr.Font = new System.Drawing.Font(Theme.MetnAilesi, 8.25F, System.Drawing.FontStyle.Bold);
            this.lblJanr.ForeColor = Theme.TextSoft;
            this.lblJanr.Location = new System.Drawing.Point(20, 314);
            this.lblJanr.Name = "lblJanr";
            this.lblJanr.Text = "Janr *";

            this.cmbJanr.BackColor = Theme.InputBg;
            this.cmbJanr.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbJanr.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbJanr.Font = new System.Drawing.Font(Theme.MetnAilesi, 9.5F);
            this.cmbJanr.ForeColor = Theme.TextDark;
            this.cmbJanr.Location = new System.Drawing.Point(20, 332);
            this.cmbJanr.Name = "cmbJanr";
            this.cmbJanr.Size = new System.Drawing.Size(168, 25);
            this.cmbJanr.SelectedIndexChanged += new System.EventHandler(this.QablaqMelumat_Deyisdi);

            // Nəşr ili
            this.lblIl.AutoSize = true;
            this.lblIl.BackColor = System.Drawing.Color.Transparent;
            this.lblIl.Font = new System.Drawing.Font(Theme.MetnAilesi, 8.25F, System.Drawing.FontStyle.Bold);
            this.lblIl.ForeColor = Theme.TextSoft;
            this.lblIl.Location = new System.Drawing.Point(206, 314);
            this.lblIl.Name = "lblIl";
            this.lblIl.Text = "Nəşr ili";

            this.nudIl.BackColor = Theme.InputBg;
            this.nudIl.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.nudIl.Font = new System.Drawing.Font(Theme.MetnAilesi, 10F);
            this.nudIl.ForeColor = Theme.TextDark;
            this.nudIl.Location = new System.Drawing.Point(206, 332);
            this.nudIl.Maximum = new decimal(new int[] { 2100, 0, 0, 0 });
            this.nudIl.Minimum = new decimal(new int[] { 1000, 0, 0, 0 });
            this.nudIl.Name = "nudIl";
            this.nudIl.Size = new System.Drawing.Size(166, 25);
            this.nudIl.Value = new decimal(new int[] { 2024, 0, 0, 0 });

            // Səhifə
            this.lblSehife.AutoSize = true;
            this.lblSehife.BackColor = System.Drawing.Color.Transparent;
            this.lblSehife.Font = new System.Drawing.Font(Theme.MetnAilesi, 8.25F, System.Drawing.FontStyle.Bold);
            this.lblSehife.ForeColor = Theme.TextSoft;
            this.lblSehife.Location = new System.Drawing.Point(20, 370);
            this.lblSehife.Name = "lblSehife";
            this.lblSehife.Text = "Səhifə sayı";

            this.nudSehife.BackColor = Theme.InputBg;
            this.nudSehife.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.nudSehife.Font = new System.Drawing.Font(Theme.MetnAilesi, 10F);
            this.nudSehife.ForeColor = Theme.TextDark;
            this.nudSehife.Location = new System.Drawing.Point(20, 388);
            this.nudSehife.Maximum = new decimal(new int[] { 20000, 0, 0, 0 });
            this.nudSehife.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudSehife.Name = "nudSehife";
            this.nudSehife.Size = new System.Drawing.Size(168, 25);
            this.nudSehife.Value = new decimal(new int[] { 100, 0, 0, 0 });

            // Nüsxə
            this.lblNusxe.AutoSize = true;
            this.lblNusxe.BackColor = System.Drawing.Color.Transparent;
            this.lblNusxe.Font = new System.Drawing.Font(Theme.MetnAilesi, 8.25F, System.Drawing.FontStyle.Bold);
            this.lblNusxe.ForeColor = Theme.TextSoft;
            this.lblNusxe.Location = new System.Drawing.Point(206, 370);
            this.lblNusxe.Name = "lblNusxe";
            this.lblNusxe.Text = "Nüsxə sayı *";

            this.nudNusxe.BackColor = Theme.InputBg;
            this.nudNusxe.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.nudNusxe.Font = new System.Drawing.Font(Theme.MetnAilesi, 10F);
            this.nudNusxe.ForeColor = Theme.TextDark;
            this.nudNusxe.Location = new System.Drawing.Point(206, 388);
            this.nudNusxe.Maximum = new decimal(new int[] { 999, 0, 0, 0 });
            this.nudNusxe.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudNusxe.Name = "nudNusxe";
            this.nudNusxe.Size = new System.Drawing.Size(166, 25);
            this.nudNusxe.Value = new decimal(new int[] { 1, 0, 0, 0 });

            // Təsvir
            this.lblTesvir.AutoSize = true;
            this.lblTesvir.BackColor = System.Drawing.Color.Transparent;
            this.lblTesvir.Font = new System.Drawing.Font(Theme.MetnAilesi, 8.25F, System.Drawing.FontStyle.Bold);
            this.lblTesvir.ForeColor = Theme.TextSoft;
            this.lblTesvir.Location = new System.Drawing.Point(20, 426);
            this.lblTesvir.Name = "lblTesvir";
            this.lblTesvir.Text = "Qısa təsvir / annotasiya";

            this.txtTesvir.BackColor = Theme.InputBg;
            this.txtTesvir.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTesvir.Font = new System.Drawing.Font(Theme.MetnAilesi, 9.5F);
            this.txtTesvir.ForeColor = Theme.TextDark;
            this.txtTesvir.Location = new System.Drawing.Point(20, 444);
            this.txtTesvir.MaxLength = 400;
            this.txtTesvir.Multiline = true;
            this.txtTesvir.Name = "txtTesvir";
            this.txtTesvir.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtTesvir.Size = new System.Drawing.Size(352, 60);

            // Elektron nüsxə
            this.lblEkitab.AutoSize = true;
            this.lblEkitab.BackColor = System.Drawing.Color.Transparent;
            this.lblEkitab.Font = new System.Drawing.Font(Theme.MetnAilesi, 8.25F, System.Drawing.FontStyle.Bold);
            this.lblEkitab.ForeColor = Theme.TextSoft;
            this.lblEkitab.Location = new System.Drawing.Point(20, 520);
            this.lblEkitab.Name = "lblEkitab";
            this.lblEkitab.Text = "Elektron nüsxə";

            this.lblEkitabVeziyyet.AutoEllipsis = true;
            this.lblEkitabVeziyyet.BackColor = System.Drawing.Color.Transparent;
            this.lblEkitabVeziyyet.Font = new System.Drawing.Font(Theme.MetnAilesi, 7.75F);
            this.lblEkitabVeziyyet.ForeColor = Theme.TextMuted;
            this.lblEkitabVeziyyet.Location = new System.Drawing.Point(116, 520);
            this.lblEkitabVeziyyet.Name = "lblEkitabVeziyyet";
            this.lblEkitabVeziyyet.Size = new System.Drawing.Size(256, 16);
            this.lblEkitabVeziyyet.Text = "Fayl seçilməyib";
            this.lblEkitabVeziyyet.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.btnFaylSec.BackColor = Theme.AccentSoft;
            this.btnFaylSec.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFaylSec.FlatAppearance.BorderSize = 0;
            this.btnFaylSec.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFaylSec.Font = new System.Drawing.Font(Theme.MetnAilesi, 8.25F, System.Drawing.FontStyle.Bold);
            this.btnFaylSec.ForeColor = Theme.AccentDark;
            this.btnFaylSec.Location = new System.Drawing.Point(20, 540);
            this.btnFaylSec.Name = "btnFaylSec";
            this.btnFaylSec.Size = new System.Drawing.Size(114, 30);
            this.btnFaylSec.Text = "Fayl seç";
            this.btnFaylSec.UseVisualStyleBackColor = false;
            this.btnFaylSec.Click += new System.EventHandler(this.btnFaylSec_Click);

            this.btnFaylAc.BackColor = Theme.PrimarySoft;
            this.btnFaylAc.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFaylAc.FlatAppearance.BorderSize = 0;
            this.btnFaylAc.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFaylAc.Font = new System.Drawing.Font(Theme.MetnAilesi, 8.25F, System.Drawing.FontStyle.Bold);
            this.btnFaylAc.ForeColor = Theme.PrimaryText;
            this.btnFaylAc.Location = new System.Drawing.Point(142, 540);
            this.btnFaylAc.Name = "btnFaylAc";
            this.btnFaylAc.Size = new System.Drawing.Size(104, 30);
            this.btnFaylAc.Text = "Aç";
            this.btnFaylAc.UseVisualStyleBackColor = false;
            this.btnFaylAc.Click += new System.EventHandler(this.btnFaylAc_Click);

            this.btnFaylSil.BackColor = Theme.RedSoft;
            this.btnFaylSil.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFaylSil.FlatAppearance.BorderSize = 0;
            this.btnFaylSil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFaylSil.Font = new System.Drawing.Font(Theme.MetnAilesi, 8.25F, System.Drawing.FontStyle.Bold);
            this.btnFaylSil.ForeColor = Theme.RedText;
            this.btnFaylSil.Location = new System.Drawing.Point(254, 540);
            this.btnFaylSil.Name = "btnFaylSil";
            this.btnFaylSil.Size = new System.Drawing.Size(118, 30);
            this.btnFaylSil.Text = "Faylı sil";
            this.btnFaylSil.UseVisualStyleBackColor = false;
            this.btnFaylSil.Click += new System.EventHandler(this.btnFaylSil_Click);

            // Form düymələri
            this.btnElave.BackColor = Theme.Primary;
            this.btnElave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnElave.FlatAppearance.BorderSize = 0;
            this.btnElave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnElave.Font = new System.Drawing.Font(Theme.MetnAilesi, 8.75F, System.Drawing.FontStyle.Bold);
            this.btnElave.ForeColor = System.Drawing.Color.White;
            this.btnElave.Location = new System.Drawing.Point(20, 588);
            this.btnElave.Name = "btnElave";
            this.btnElave.Size = new System.Drawing.Size(82, 38);
            this.btnElave.Text = "Əlavə et";
            this.btnElave.UseVisualStyleBackColor = false;
            this.btnElave.Click += new System.EventHandler(this.btnElave_Click);

            this.btnYenile.BackColor = Theme.BlueSoft;
            this.btnYenile.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnYenile.FlatAppearance.BorderSize = 0;
            this.btnYenile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnYenile.Font = new System.Drawing.Font(Theme.MetnAilesi, 8.75F, System.Drawing.FontStyle.Bold);
            this.btnYenile.ForeColor = Theme.BlueText;
            this.btnYenile.Location = new System.Drawing.Point(110, 588);
            this.btnYenile.Name = "btnYenile";
            this.btnYenile.Size = new System.Drawing.Size(82, 38);
            this.btnYenile.Text = "Yenilə";
            this.btnYenile.UseVisualStyleBackColor = false;
            this.btnYenile.Click += new System.EventHandler(this.btnYenile_Click);

            this.btnSil.BackColor = Theme.RedSoft;
            this.btnSil.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSil.FlatAppearance.BorderSize = 0;
            this.btnSil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSil.Font = new System.Drawing.Font(Theme.MetnAilesi, 8.75F, System.Drawing.FontStyle.Bold);
            this.btnSil.ForeColor = Theme.RedText;
            this.btnSil.Location = new System.Drawing.Point(200, 588);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(82, 38);
            this.btnSil.Text = "Sil";
            this.btnSil.UseVisualStyleBackColor = false;
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);

            this.btnTemizle.BackColor = Theme.SoftGrayBg;
            this.btnTemizle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTemizle.FlatAppearance.BorderSize = 0;
            this.btnTemizle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTemizle.Font = new System.Drawing.Font(Theme.MetnAilesi, 8.75F, System.Drawing.FontStyle.Bold);
            this.btnTemizle.ForeColor = Theme.SoftGrayText;
            this.btnTemizle.Location = new System.Drawing.Point(290, 588);
            this.btnTemizle.Name = "btnTemizle";
            this.btnTemizle.Size = new System.Drawing.Size(82, 38);
            this.btnTemizle.Text = "Təmizlə";
            this.btnTemizle.UseVisualStyleBackColor = false;
            this.btnTemizle.Click += new System.EventHandler(this.btnTemizle_Click);

            this.pnlForm.Controls.Add(this.lblFormTitle);
            this.pnlForm.Controls.Add(this.picQablaq);
            this.pnlForm.Controls.Add(this.lblQablaq);
            this.pnlForm.Controls.Add(this.lblQablaqAlt);
            this.pnlForm.Controls.Add(this.btnQablaqSec);
            this.pnlForm.Controls.Add(this.btnQablaqSil);
            this.pnlForm.Controls.Add(this.lblAd);
            this.pnlForm.Controls.Add(this.txtAd);
            this.pnlForm.Controls.Add(this.lblMuellif);
            this.pnlForm.Controls.Add(this.txtMuellif);
            this.pnlForm.Controls.Add(this.lblJanr);
            this.pnlForm.Controls.Add(this.cmbJanr);
            this.pnlForm.Controls.Add(this.lblIl);
            this.pnlForm.Controls.Add(this.nudIl);
            this.pnlForm.Controls.Add(this.lblSehife);
            this.pnlForm.Controls.Add(this.nudSehife);
            this.pnlForm.Controls.Add(this.lblNusxe);
            this.pnlForm.Controls.Add(this.nudNusxe);
            this.pnlForm.Controls.Add(this.lblTesvir);
            this.pnlForm.Controls.Add(this.txtTesvir);
            this.pnlForm.Controls.Add(this.lblEkitab);
            this.pnlForm.Controls.Add(this.lblEkitabVeziyyet);
            this.pnlForm.Controls.Add(this.btnFaylSec);
            this.pnlForm.Controls.Add(this.btnFaylAc);
            this.pnlForm.Controls.Add(this.btnFaylSil);
            this.pnlForm.Controls.Add(this.btnElave);
            this.pnlForm.Controls.Add(this.btnYenile);
            this.pnlForm.Controls.Add(this.btnSil);
            this.pnlForm.Controls.Add(this.btnTemizle);

            // ============================================================
            // SAĞ KART: KİTAB SİYAHISI
            // ============================================================
            this.pnlList.BackColor = Theme.Surface;
            this.pnlList.Location = new System.Drawing.Point(432, 78);
            this.pnlList.Name = "pnlList";
            this.pnlList.Size = new System.Drawing.Size(724, 642);

            this.txtAxtar.BackColor = Theme.InputBg;
            this.txtAxtar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAxtar.Font = new System.Drawing.Font(Theme.MetnAilesi, 9.5F);
            this.txtAxtar.ForeColor = Theme.TextDark;
            this.txtAxtar.Location = new System.Drawing.Point(18, 16);
            this.txtAxtar.Name = "txtAxtar";
            this.txtAxtar.PlaceholderText = "Ad, müəllif, janr və ya kod ilə axtar...";
            this.txtAxtar.Size = new System.Drawing.Size(276, 25);
            this.txtAxtar.TextChanged += new System.EventHandler(this.Filter_Deyisdi);

            this.picAxtar.BackColor = Theme.InputBg;
            this.picAxtar.Location = new System.Drawing.Point(298, 21);
            this.picAxtar.Name = "picAxtar";
            this.picAxtar.Size = new System.Drawing.Size(16, 16);
            this.picAxtar.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picAxtar.TabStop = false;

            this.cmbFilter.BackColor = Theme.InputBg;
            this.cmbFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFilter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbFilter.Font = new System.Drawing.Font(Theme.MetnAilesi, 9.5F);
            this.cmbFilter.ForeColor = Theme.TextDark;
            this.cmbFilter.Location = new System.Drawing.Point(326, 16);
            this.cmbFilter.Name = "cmbFilter";
            this.cmbFilter.Size = new System.Drawing.Size(166, 25);
            this.cmbFilter.SelectedIndexChanged += new System.EventHandler(this.Filter_Deyisdi);

            this.chkMovcud.AutoSize = true;
            this.chkMovcud.BackColor = System.Drawing.Color.Transparent;
            this.chkMovcud.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkMovcud.Font = new System.Drawing.Font(Theme.MetnAilesi, 9F);
            this.chkMovcud.ForeColor = Theme.TextSoft;
            this.chkMovcud.Location = new System.Drawing.Point(502, 21);
            this.chkMovcud.Name = "chkMovcud";
            this.chkMovcud.Text = "Yalnız mövcud olanlar";
            this.chkMovcud.UseVisualStyleBackColor = false;
            this.chkMovcud.CheckedChanged += new System.EventHandler(this.Filter_Deyisdi);

            this.lblSay.AutoSize = true;
            this.lblSay.BackColor = System.Drawing.Color.Transparent;
            this.lblSay.Font = new System.Drawing.Font(Theme.MetnAilesi, 8.25F);
            this.lblSay.ForeColor = Theme.TextMuted;
            this.lblSay.Location = new System.Drawing.Point(20, 56);
            this.lblSay.Name = "lblSay";
            this.lblSay.Text = "0 kitab";

            this.btnSifirla.BackColor = Theme.SoftGrayBg;
            this.btnSifirla.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSifirla.FlatAppearance.BorderSize = 0;
            this.btnSifirla.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSifirla.Font = new System.Drawing.Font(Theme.MetnAilesi, 8.25F, System.Drawing.FontStyle.Bold);
            this.btnSifirla.ForeColor = Theme.SoftGrayText;
            this.btnSifirla.Location = new System.Drawing.Point(634, 51);
            this.btnSifirla.Name = "btnSifirla";
            this.btnSifirla.Size = new System.Drawing.Size(72, 28);
            this.btnSifirla.Text = "Sıfırla";
            this.btnSifirla.UseVisualStyleBackColor = false;
            this.btnSifirla.Click += new System.EventHandler(this.btnSifirla_Click);

            // Cədvəl
            basliqStill.BackColor = Theme.SageSoft;
            basliqStill.ForeColor = Theme.TextSoft;
            basliqStill.SelectionBackColor = Theme.SageSoft;
            basliqStill.SelectionForeColor = Theme.TextSoft;
            ortaBasliqStill.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            setirStill.Padding = new System.Windows.Forms.Padding(8, 0, 4, 0);
            ortaStill.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;

            this.dgvKitablar.AllowUserToAddRows = false;
            this.dgvKitablar.AllowUserToDeleteRows = false;
            this.dgvKitablar.AllowUserToResizeRows = false;
            this.dgvKitablar.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvKitablar.BackgroundColor = Theme.Surface;
            this.dgvKitablar.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvKitablar.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvKitablar.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvKitablar.ColumnHeadersDefaultCellStyle = basliqStill;
            this.dgvKitablar.ColumnHeadersHeight = 36;
            this.dgvKitablar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvKitablar.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colKod, this.colAd, this.colMuellif, this.colJanr, this.colIl, this.colSehife, this.colNusxe, this.colMovcud, this.colEkitab });
            this.dgvKitablar.DefaultCellStyle = setirStill;
            this.dgvKitablar.GridColor = Theme.GridLine;
            this.dgvKitablar.Location = new System.Drawing.Point(18, 88);
            this.dgvKitablar.MultiSelect = false;
            this.dgvKitablar.Name = "dgvKitablar";
            this.dgvKitablar.ReadOnly = true;
            this.dgvKitablar.RowHeadersVisible = false;
            this.dgvKitablar.RowTemplate.Height = 34;
            this.dgvKitablar.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvKitablar.Size = new System.Drawing.Size(688, 536);
            this.dgvKitablar.TabIndex = 0;
            this.dgvKitablar.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvKitablar_CellFormatting);
            this.dgvKitablar.SelectionChanged += new System.EventHandler(this.dgvKitablar_SelectionChanged);

            this.colKod.FillWeight = 76F;
            this.colKod.HeaderText = "Kod";
            this.colKod.MinimumWidth = 74;
            this.colKod.Name = "colKod";
            this.colKod.ReadOnly = true;

            this.colAd.FillWeight = 132F;
            this.colAd.HeaderText = "Ad";
            this.colAd.MinimumWidth = 80;
            this.colAd.Name = "colAd";
            this.colAd.ReadOnly = true;

            this.colMuellif.FillWeight = 100F;
            this.colMuellif.HeaderText = "Müəllif";
            this.colMuellif.MinimumWidth = 70;
            this.colMuellif.Name = "colMuellif";
            this.colMuellif.ReadOnly = true;

            this.colJanr.FillWeight = 100F;
            this.colJanr.HeaderText = "Janr";
            this.colJanr.MinimumWidth = 98;
            this.colJanr.Name = "colJanr";
            this.colJanr.ReadOnly = true;

            this.colIl.DefaultCellStyle = ortaStill;
            this.colIl.FillWeight = 42F;
            this.colIl.HeaderText = "İl";
            this.colIl.MinimumWidth = 42;
            this.colIl.Name = "colIl";
            this.colIl.ReadOnly = true;
            this.colIl.HeaderCell.Style = ortaBasliqStill;

            this.colSehife.DefaultCellStyle = ortaStill;
            this.colSehife.FillWeight = 48F;
            this.colSehife.HeaderText = "Səh.";
            this.colSehife.MinimumWidth = 46;
            this.colSehife.Name = "colSehife";
            this.colSehife.ReadOnly = true;
            this.colSehife.HeaderCell.Style = ortaBasliqStill;

            this.colNusxe.DefaultCellStyle = ortaStill;
            this.colNusxe.FillWeight = 52F;
            this.colNusxe.HeaderText = "Nüsxə";
            this.colNusxe.MinimumWidth = 52;
            this.colNusxe.Name = "colNusxe";
            this.colNusxe.ReadOnly = true;

            this.colMovcud.DefaultCellStyle = ortaStill;
            this.colMovcud.FillWeight = 64F;
            this.colMovcud.HeaderText = "Mövcud";
            this.colMovcud.MinimumWidth = 64;
            this.colMovcud.Name = "colMovcud";
            this.colMovcud.ReadOnly = true;

            this.colEkitab.DefaultCellStyle = ortaStill;
            this.colEkitab.FillWeight = 60F;
            this.colEkitab.HeaderText = "E-kitab";
            this.colEkitab.MinimumWidth = 60;
            this.colEkitab.Name = "colEkitab";
            this.colEkitab.ReadOnly = true;

            this.pnlList.Controls.Add(this.picAxtar);
            this.pnlList.Controls.Add(this.txtAxtar);
            this.pnlList.Controls.Add(this.cmbFilter);
            this.pnlList.Controls.Add(this.chkMovcud);
            this.pnlList.Controls.Add(this.lblSay);
            this.pnlList.Controls.Add(this.btnSifirla);
            this.pnlList.Controls.Add(this.dgvKitablar);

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
            ((System.ComponentModel.ISupportInitialize)(this.picQablaq)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudIl)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudSehife)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudNusxe)).EndInit();
            this.pnlList.ResumeLayout(false);
            this.pnlList.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKitablar)).EndInit();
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
        private System.Windows.Forms.PictureBox picQablaq;
        private System.Windows.Forms.Label lblQablaq;
        private System.Windows.Forms.Label lblQablaqAlt;
        private System.Windows.Forms.Button btnQablaqSec;
        private System.Windows.Forms.Button btnQablaqSil;
        private System.Windows.Forms.Label lblAd;
        private System.Windows.Forms.TextBox txtAd;
        private System.Windows.Forms.Label lblMuellif;
        private System.Windows.Forms.TextBox txtMuellif;
        private System.Windows.Forms.Label lblJanr;
        private System.Windows.Forms.ComboBox cmbJanr;
        private System.Windows.Forms.Label lblIl;
        private System.Windows.Forms.NumericUpDown nudIl;
        private System.Windows.Forms.Label lblSehife;
        private System.Windows.Forms.NumericUpDown nudSehife;
        private System.Windows.Forms.Label lblNusxe;
        private System.Windows.Forms.NumericUpDown nudNusxe;
        private System.Windows.Forms.Label lblTesvir;
        private System.Windows.Forms.TextBox txtTesvir;
        private System.Windows.Forms.Label lblEkitab;
        private System.Windows.Forms.Label lblEkitabVeziyyet;
        private System.Windows.Forms.Button btnFaylSec;
        private System.Windows.Forms.Button btnFaylAc;
        private System.Windows.Forms.Button btnFaylSil;
        private System.Windows.Forms.Button btnElave;
        private System.Windows.Forms.Button btnYenile;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.Button btnTemizle;
        private System.Windows.Forms.Panel pnlList;
        private System.Windows.Forms.TextBox txtAxtar;
        private System.Windows.Forms.PictureBox picAxtar;
        private System.Windows.Forms.ComboBox cmbFilter;
        private System.Windows.Forms.CheckBox chkMovcud;
        private System.Windows.Forms.Label lblSay;
        private System.Windows.Forms.Button btnSifirla;
        private System.Windows.Forms.DataGridView dgvKitablar;
        private System.Windows.Forms.DataGridViewTextBoxColumn colKod;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAd;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMuellif;
        private System.Windows.Forms.DataGridViewTextBoxColumn colJanr;
        private System.Windows.Forms.DataGridViewTextBoxColumn colIl;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSehife;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNusxe;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMovcud;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEkitab;
        private System.Windows.Forms.ErrorProvider errorProvider1;
    }
}
