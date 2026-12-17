namespace ElektronKitabxanaSistemi
{
    partial class MainForm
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

            // ---------- ÜST ZOLAĞA (tünd meşə yaşılı) ----------
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.picLogo = new System.Windows.Forms.PictureBox();
            this.lblBrand = new System.Windows.Forms.Label();
            this.lblBrandAlt = new System.Windows.Forms.Label();
            this.btnNavPanel = new System.Windows.Forms.Button();
            this.btnNavKitablar = new System.Windows.Forms.Button();
            this.btnNavOxucular = new System.Windows.Forms.Button();
            this.btnNavVerilisler = new System.Windows.Forms.Button();
            this.btnNavHesabatlar = new System.Windows.Forms.Button();
            this.btnNavHaqqinda = new System.Windows.Forms.Button();
            this.pnlAvatar = new System.Windows.Forms.Panel();
            this.lblUser = new System.Windows.Forms.Label();
            this.lblRole = new System.Windows.Forms.Label();
            this.btnCixis = new System.Windows.Forms.Button();

            // ---------- BAŞLIQ SƏTRİ ----------
            this.lblPageTitle = new System.Windows.Forms.Label();
            this.lblSaat = new System.Windows.Forms.Label();

            // ---------- HERO (afişa kartı) ----------
            this.pnlHero = new System.Windows.Forms.Panel();
            this.lblHeroKicker = new System.Windows.Forms.Label();
            this.lblHeroTitle = new System.Windows.Forms.Label();
            this.lblHeroAlt = new System.Windows.Forms.Label();
            this.btnHeroKitablar = new System.Windows.Forms.Button();
            this.btnHeroVer = new System.Windows.Forms.Button();

            // ---------- KPI KARTLARI ----------
            this.pnlKpi1 = new System.Windows.Forms.Panel();
            this.lblKpi1Title = new System.Windows.Forms.Label();
            this.lblKpi1Value = new System.Windows.Forms.Label();
            this.lblKpi1Sub = new System.Windows.Forms.Label();
            this.picKpi1 = new System.Windows.Forms.PictureBox();
            this.pnlKpi2 = new System.Windows.Forms.Panel();
            this.lblKpi2Title = new System.Windows.Forms.Label();
            this.lblKpi2Value = new System.Windows.Forms.Label();
            this.lblKpi2Sub = new System.Windows.Forms.Label();
            this.picKpi2 = new System.Windows.Forms.PictureBox();
            this.pnlKpi3 = new System.Windows.Forms.Panel();
            this.lblKpi3Title = new System.Windows.Forms.Label();
            this.lblKpi3Value = new System.Windows.Forms.Label();
            this.lblKpi3Sub = new System.Windows.Forms.Label();
            this.picKpi3 = new System.Windows.Forms.PictureBox();
            this.pnlKpi4 = new System.Windows.Forms.Panel();
            this.lblKpi4Title = new System.Windows.Forms.Label();
            this.lblKpi4Value = new System.Windows.Forms.Label();
            this.lblKpi4Sub = new System.Windows.Forms.Label();
            this.picKpi4 = new System.Windows.Forms.PictureBox();

            // ---------- RƏF KARTI ----------
            this.pnlShelf = new System.Windows.Forms.Panel();
            this.lblShelfTitle = new System.Windows.Forms.Label();
            this.lblShelfAlt = new System.Windows.Forms.Label();
            this.btnShelfHamisi = new System.Windows.Forms.Button();

            // ---------- SON VERİLİŞLƏR KARTI ----------
            this.pnlLoans = new System.Windows.Forms.Panel();
            this.lblLoansTitle = new System.Windows.Forms.Label();
            this.btnLoansHamisi = new System.Windows.Forms.Button();

            // ---------- QAYTARILMALI KARTI ----------
            this.pnlDue = new System.Windows.Forms.Panel();
            this.lblDueTitle = new System.Windows.Forms.Label();
            this.lblDueAlt = new System.Windows.Forms.Label();

            // ---------- SÜRƏTLİ ƏMRLƏR KARTI ----------
            this.pnlQuick = new System.Windows.Forms.Panel();
            this.lblQuickTitle = new System.Windows.Forms.Label();
            this.btnPaneliYenile = new System.Windows.Forms.Button();
            this.btnQuickVer = new System.Windows.Forms.Button();
            this.btnQuickOxucu = new System.Windows.Forms.Button();
            this.btnQuickHesabat = new System.Windows.Forms.Button();
            this.btnQuickYedek = new System.Windows.Forms.Button();

            this.timerSaat = new System.Windows.Forms.Timer(this.components);

            // ============================================================
            // PƏNCƏRƏ
            // ============================================================
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = Theme.Bg;
            this.ClientSize = new System.Drawing.Size(1280, 800);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.KeyPreview = true;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Elektron Kitabxana Sistemi";
            this.Load += new System.EventHandler(this.MainForm_Load);

            // ============================================================
            // ÜST ZOLAQ
            // ============================================================
            this.pnlHeader.BackColor = Theme.SidebarBg;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1280, 84);
            this.pnlHeader.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlHeader_Paint);

            this.picLogo.BackColor = System.Drawing.Color.Transparent;
            this.picLogo.Location = new System.Drawing.Point(26, 20);
            this.picLogo.Name = "picLogo";
            this.picLogo.Size = new System.Drawing.Size(44, 44);
            this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLogo.TabStop = false;

            this.lblBrand.AutoSize = true;
            this.lblBrand.BackColor = System.Drawing.Color.Transparent;
            this.lblBrand.Font = new System.Drawing.Font(Theme.BasliqAilesi, 15F, System.Drawing.FontStyle.Bold);
            this.lblBrand.ForeColor = Theme.SidebarText;
            this.lblBrand.Location = new System.Drawing.Point(80, 17);
            this.lblBrand.Name = "lblBrand";
            this.lblBrand.Text = "Elektron Kitabxana";

            this.lblBrandAlt.AutoSize = true;
            this.lblBrandAlt.BackColor = System.Drawing.Color.Transparent;
            this.lblBrandAlt.Font = new System.Drawing.Font(Theme.MetnAilesi, 7F, System.Drawing.FontStyle.Bold);
            this.lblBrandAlt.ForeColor = Theme.Gold;
            this.lblBrandAlt.Location = new System.Drawing.Point(83, 47);
            this.lblBrandAlt.Name = "lblBrandAlt";
            this.lblBrandAlt.Text = "RƏQƏMSAL KİTABXANA";

            // Naviqasiya düymələri (pill formalı, aktiv bölmə açıq yaşıl fonda)
            this.btnNavPanel.BackColor = Theme.SidebarActive;
            this.btnNavPanel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavPanel.FlatAppearance.BorderSize = 0;
            this.btnNavPanel.FlatAppearance.MouseDownBackColor = Theme.SidebarActive;
            this.btnNavPanel.FlatAppearance.MouseOverBackColor = Theme.SidebarHover;
            this.btnNavPanel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavPanel.Font = new System.Drawing.Font(Theme.MetnAilesi, 9F, System.Drawing.FontStyle.Bold);
            this.btnNavPanel.ForeColor = System.Drawing.Color.White;
            this.btnNavPanel.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavPanel.Location = new System.Drawing.Point(280, 23);
            this.btnNavPanel.Name = "btnNavPanel";
            this.btnNavPanel.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnNavPanel.Size = new System.Drawing.Size(140, 38);
            this.btnNavPanel.TabStop = false;
            this.btnNavPanel.Text = "İdarə paneli";
            this.btnNavPanel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavPanel.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnNavPanel.UseVisualStyleBackColor = false;
            this.btnNavPanel.Click += new System.EventHandler(this.btnNavPanel_Click);

            this.btnNavKitablar.BackColor = Theme.SidebarBg;
            this.btnNavKitablar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavKitablar.FlatAppearance.BorderSize = 0;
            this.btnNavKitablar.FlatAppearance.MouseDownBackColor = Theme.SidebarActive;
            this.btnNavKitablar.FlatAppearance.MouseOverBackColor = Theme.SidebarHover;
            this.btnNavKitablar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavKitablar.Font = new System.Drawing.Font(Theme.MetnAilesi, 9F, System.Drawing.FontStyle.Bold);
            this.btnNavKitablar.ForeColor = Theme.SidebarText;
            this.btnNavKitablar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavKitablar.Location = new System.Drawing.Point(424, 23);
            this.btnNavKitablar.Name = "btnNavKitablar";
            this.btnNavKitablar.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnNavKitablar.Size = new System.Drawing.Size(104, 38);
            this.btnNavKitablar.TabStop = false;
            this.btnNavKitablar.Text = "Kitablar";
            this.btnNavKitablar.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavKitablar.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnNavKitablar.UseVisualStyleBackColor = false;
            this.btnNavKitablar.Click += new System.EventHandler(this.btnNavKitablar_Click);

            this.btnNavOxucular.BackColor = Theme.SidebarBg;
            this.btnNavOxucular.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavOxucular.FlatAppearance.BorderSize = 0;
            this.btnNavOxucular.FlatAppearance.MouseDownBackColor = Theme.SidebarActive;
            this.btnNavOxucular.FlatAppearance.MouseOverBackColor = Theme.SidebarHover;
            this.btnNavOxucular.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavOxucular.Font = new System.Drawing.Font(Theme.MetnAilesi, 9F, System.Drawing.FontStyle.Bold);
            this.btnNavOxucular.ForeColor = Theme.SidebarText;
            this.btnNavOxucular.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavOxucular.Location = new System.Drawing.Point(532, 23);
            this.btnNavOxucular.Name = "btnNavOxucular";
            this.btnNavOxucular.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnNavOxucular.Size = new System.Drawing.Size(114, 38);
            this.btnNavOxucular.TabStop = false;
            this.btnNavOxucular.Text = "Oxucular";
            this.btnNavOxucular.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavOxucular.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnNavOxucular.UseVisualStyleBackColor = false;
            this.btnNavOxucular.Click += new System.EventHandler(this.btnNavOxucular_Click);

            this.btnNavVerilisler.BackColor = Theme.SidebarBg;
            this.btnNavVerilisler.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavVerilisler.FlatAppearance.BorderSize = 0;
            this.btnNavVerilisler.FlatAppearance.MouseDownBackColor = Theme.SidebarActive;
            this.btnNavVerilisler.FlatAppearance.MouseOverBackColor = Theme.SidebarHover;
            this.btnNavVerilisler.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavVerilisler.Font = new System.Drawing.Font(Theme.MetnAilesi, 9F, System.Drawing.FontStyle.Bold);
            this.btnNavVerilisler.ForeColor = Theme.SidebarText;
            this.btnNavVerilisler.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavVerilisler.Location = new System.Drawing.Point(650, 23);
            this.btnNavVerilisler.Name = "btnNavVerilisler";
            this.btnNavVerilisler.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnNavVerilisler.Size = new System.Drawing.Size(118, 38);
            this.btnNavVerilisler.TabStop = false;
            this.btnNavVerilisler.Text = "Verilişlər";
            this.btnNavVerilisler.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavVerilisler.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnNavVerilisler.UseVisualStyleBackColor = false;
            this.btnNavVerilisler.Click += new System.EventHandler(this.btnNavVerilisler_Click);

            this.btnNavHesabatlar.BackColor = Theme.SidebarBg;
            this.btnNavHesabatlar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavHesabatlar.FlatAppearance.BorderSize = 0;
            this.btnNavHesabatlar.FlatAppearance.MouseDownBackColor = Theme.SidebarActive;
            this.btnNavHesabatlar.FlatAppearance.MouseOverBackColor = Theme.SidebarHover;
            this.btnNavHesabatlar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavHesabatlar.Font = new System.Drawing.Font(Theme.MetnAilesi, 9F, System.Drawing.FontStyle.Bold);
            this.btnNavHesabatlar.ForeColor = Theme.SidebarText;
            this.btnNavHesabatlar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavHesabatlar.Location = new System.Drawing.Point(772, 23);
            this.btnNavHesabatlar.Name = "btnNavHesabatlar";
            this.btnNavHesabatlar.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnNavHesabatlar.Size = new System.Drawing.Size(116, 38);
            this.btnNavHesabatlar.TabStop = false;
            this.btnNavHesabatlar.Text = "Hesabatlar";
            this.btnNavHesabatlar.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavHesabatlar.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnNavHesabatlar.UseVisualStyleBackColor = false;
            this.btnNavHesabatlar.Click += new System.EventHandler(this.btnNavHesabatlar_Click);

            this.btnNavHaqqinda.BackColor = Theme.SidebarBg;
            this.btnNavHaqqinda.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavHaqqinda.FlatAppearance.BorderSize = 0;
            this.btnNavHaqqinda.FlatAppearance.MouseDownBackColor = Theme.SidebarActive;
            this.btnNavHaqqinda.FlatAppearance.MouseOverBackColor = Theme.SidebarHover;
            this.btnNavHaqqinda.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavHaqqinda.Font = new System.Drawing.Font(Theme.MetnAilesi, 9F, System.Drawing.FontStyle.Bold);
            this.btnNavHaqqinda.ForeColor = Theme.SidebarText;
            this.btnNavHaqqinda.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavHaqqinda.Location = new System.Drawing.Point(892, 23);
            this.btnNavHaqqinda.Name = "btnNavHaqqinda";
            this.btnNavHaqqinda.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnNavHaqqinda.Size = new System.Drawing.Size(110, 38);
            this.btnNavHaqqinda.TabStop = false;
            this.btnNavHaqqinda.Text = "Haqqında";
            this.btnNavHaqqinda.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavHaqqinda.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnNavHaqqinda.UseVisualStyleBackColor = false;
            this.btnNavHaqqinda.Click += new System.EventHandler(this.btnNavHaqqinda_Click);

            // İstifadəçi bloku
            this.pnlAvatar.BackColor = Theme.SidebarActive;
            this.pnlAvatar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pnlAvatar.Location = new System.Drawing.Point(1078, 23);
            this.pnlAvatar.Name = "pnlAvatar";
            this.pnlAvatar.Size = new System.Drawing.Size(38, 38);
            this.pnlAvatar.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlAvatar_Paint);
            this.pnlAvatar.Click += new System.EventHandler(this.btnNavHaqqinda_Click);

            this.lblUser.AutoSize = true;
            this.lblUser.BackColor = System.Drawing.Color.Transparent;
            this.lblUser.Font = new System.Drawing.Font(Theme.MetnAilesi, 9.5F, System.Drawing.FontStyle.Bold);
            this.lblUser.ForeColor = Theme.SidebarText;
            this.lblUser.Location = new System.Drawing.Point(1126, 21);
            this.lblUser.Name = "lblUser";
            this.lblUser.Text = "Admin";

            this.lblRole.AutoSize = true;
            this.lblRole.BackColor = System.Drawing.Color.Transparent;
            this.lblRole.Font = new System.Drawing.Font(Theme.MetnAilesi, 7.5F);
            this.lblRole.ForeColor = Theme.SidebarMuted;
            this.lblRole.Location = new System.Drawing.Point(1127, 42);
            this.lblRole.Name = "lblRole";
            this.lblRole.Text = "Kitabxanaçı";

            this.btnCixis.BackColor = Theme.SidebarBg;
            this.btnCixis.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCixis.FlatAppearance.BorderSize = 0;
            this.btnCixis.FlatAppearance.MouseDownBackColor = Theme.DangerDark;
            this.btnCixis.FlatAppearance.MouseOverBackColor = Theme.SidebarHover;
            this.btnCixis.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCixis.Font = new System.Drawing.Font(Theme.MetnAilesi, 8.75F, System.Drawing.FontStyle.Bold);
            this.btnCixis.ForeColor = Theme.SidebarText;
            this.btnCixis.Location = new System.Drawing.Point(1194, 25);
            this.btnCixis.Name = "btnCixis";
            this.btnCixis.Size = new System.Drawing.Size(62, 34);
            this.btnCixis.TabStop = false;
            this.btnCixis.Text = "Çıxış";
            this.btnCixis.UseVisualStyleBackColor = false;
            this.btnCixis.Click += new System.EventHandler(this.btnCixis_Click);

            this.pnlHeader.Controls.Add(this.picLogo);
            this.pnlHeader.Controls.Add(this.lblBrand);
            this.pnlHeader.Controls.Add(this.lblBrandAlt);
            this.pnlHeader.Controls.Add(this.btnNavPanel);
            this.pnlHeader.Controls.Add(this.btnNavKitablar);
            this.pnlHeader.Controls.Add(this.btnNavOxucular);
            this.pnlHeader.Controls.Add(this.btnNavVerilisler);
            this.pnlHeader.Controls.Add(this.btnNavHesabatlar);
            this.pnlHeader.Controls.Add(this.btnNavHaqqinda);
            this.pnlHeader.Controls.Add(this.pnlAvatar);
            this.pnlHeader.Controls.Add(this.lblUser);
            this.pnlHeader.Controls.Add(this.lblRole);
            this.pnlHeader.Controls.Add(this.btnCixis);

            // ============================================================
            // BAŞLIQ SƏTRİ
            // ============================================================
            this.lblPageTitle.AutoSize = true;
            this.lblPageTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblPageTitle.Font = new System.Drawing.Font(Theme.BasliqAilesi, 15F, System.Drawing.FontStyle.Bold);
            this.lblPageTitle.ForeColor = Theme.TextDark;
            this.lblPageTitle.Location = new System.Drawing.Point(30, 98);
            this.lblPageTitle.Name = "lblPageTitle";
            this.lblPageTitle.Text = "İdarəetmə paneli";

            this.lblSaat.BackColor = System.Drawing.Color.Transparent;
            this.lblSaat.Font = new System.Drawing.Font(Theme.MetnAilesi, 8.5F);
            this.lblSaat.ForeColor = Theme.TextMuted;
            this.lblSaat.Location = new System.Drawing.Point(780, 104);
            this.lblSaat.Name = "lblSaat";
            this.lblSaat.Size = new System.Drawing.Size(472, 18);
            this.lblSaat.Text = "";
            this.lblSaat.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            // ============================================================
            // HERO KARTI
            // ============================================================
            this.pnlHero.BackColor = Theme.SidebarBg;
            this.pnlHero.Location = new System.Drawing.Point(28, 132);
            this.pnlHero.Name = "pnlHero";
            this.pnlHero.Size = new System.Drawing.Size(1224, 160);
            this.pnlHero.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlHero_Paint);

            this.lblHeroKicker.AutoSize = true;
            this.lblHeroKicker.BackColor = System.Drawing.Color.Transparent;
            this.lblHeroKicker.Font = new System.Drawing.Font(Theme.MetnAilesi, 7.5F, System.Drawing.FontStyle.Bold);
            this.lblHeroKicker.ForeColor = Theme.Gold;
            this.lblHeroKicker.Location = new System.Drawing.Point(32, 20);
            this.lblHeroKicker.Name = "lblHeroKicker";
            this.lblHeroKicker.Text = "XOŞ GƏLMİSİNİZ, ADMIN";

            this.lblHeroTitle.AutoSize = true;
            this.lblHeroTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblHeroTitle.Font = new System.Drawing.Font(Theme.BasliqAilesi, 21F, System.Drawing.FontStyle.Bold);
            this.lblHeroTitle.ForeColor = System.Drawing.Color.White;
            this.lblHeroTitle.Location = new System.Drawing.Point(29, 38);
            this.lblHeroTitle.Name = "lblHeroTitle";
            this.lblHeroTitle.Text = "Kitabxananız rəqəmsal rəfdə.";
            this.lblHeroTitle.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Pencere_MouseDown);

            this.lblHeroAlt.AutoSize = true;
            this.lblHeroAlt.BackColor = System.Drawing.Color.Transparent;
            this.lblHeroAlt.Font = new System.Drawing.Font(Theme.MetnAilesi, 9.25F);
            this.lblHeroAlt.ForeColor = System.Drawing.Color.FromArgb(202, 224, 214);
            this.lblHeroAlt.Location = new System.Drawing.Point(32, 80);
            this.lblHeroAlt.Name = "lblHeroAlt";
            this.lblHeroAlt.Text = "Kataloqu idarə edin, oxucuları qeydiyyata alın və kitabları bir kliklə verin.";

            this.btnHeroKitablar.BackColor = Theme.Gold;
            this.btnHeroKitablar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHeroKitablar.FlatAppearance.BorderSize = 0;
            this.btnHeroKitablar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHeroKitablar.Font = new System.Drawing.Font(Theme.MetnAilesi, 9F, System.Drawing.FontStyle.Bold);
            this.btnHeroKitablar.ForeColor = Theme.SidebarBg;
            this.btnHeroKitablar.Location = new System.Drawing.Point(30, 106);
            this.btnHeroKitablar.Name = "btnHeroKitablar";
            this.btnHeroKitablar.Size = new System.Drawing.Size(134, 36);
            this.btnHeroKitablar.TabStop = false;
            this.btnHeroKitablar.Text = "Kataloqa bax";
            this.btnHeroKitablar.UseVisualStyleBackColor = false;
            this.btnHeroKitablar.Click += new System.EventHandler(this.btnHeroKitablar_Click);

            this.btnHeroVer.BackColor = System.Drawing.Color.FromArgb(32, 104, 83);
            this.btnHeroVer.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHeroVer.FlatAppearance.BorderSize = 0;
            this.btnHeroVer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHeroVer.Font = new System.Drawing.Font(Theme.MetnAilesi, 9F, System.Drawing.FontStyle.Bold);
            this.btnHeroVer.ForeColor = Theme.SidebarText;
            this.btnHeroVer.Location = new System.Drawing.Point(174, 106);
            this.btnHeroVer.Name = "btnHeroVer";
            this.btnHeroVer.Size = new System.Drawing.Size(120, 36);
            this.btnHeroVer.TabStop = false;
            this.btnHeroVer.Text = "Kitab ver";
            this.btnHeroVer.UseVisualStyleBackColor = false;
            this.btnHeroVer.Click += new System.EventHandler(this.btnHeroVer_Click);

            this.pnlHero.Controls.Add(this.lblHeroKicker);
            this.pnlHero.Controls.Add(this.lblHeroTitle);
            this.pnlHero.Controls.Add(this.lblHeroAlt);
            this.pnlHero.Controls.Add(this.btnHeroKitablar);
            this.pnlHero.Controls.Add(this.btnHeroVer);

            // ============================================================
            // KPI KARTLARI
            // ============================================================
            this.pnlKpi1.BackColor = Theme.Surface;
            this.pnlKpi1.Location = new System.Drawing.Point(28, 306);
            this.pnlKpi1.Name = "pnlKpi1";
            this.pnlKpi1.Size = new System.Drawing.Size(297, 92);
            this.lblKpi1Title.AutoSize = true;
            this.lblKpi1Title.BackColor = System.Drawing.Color.Transparent;
            this.lblKpi1Title.Font = new System.Drawing.Font(Theme.MetnAilesi, 7.5F, System.Drawing.FontStyle.Bold);
            this.lblKpi1Title.ForeColor = Theme.TextMuted;
            this.lblKpi1Title.Location = new System.Drawing.Point(20, 14);
            this.lblKpi1Title.Text = "KİTAB NÖVLƏRİ";
            this.lblKpi1Value.AutoSize = true;
            this.lblKpi1Value.BackColor = System.Drawing.Color.Transparent;
            this.lblKpi1Value.Font = new System.Drawing.Font(Theme.BasliqAilesi, 23F, System.Drawing.FontStyle.Bold);
            this.lblKpi1Value.ForeColor = Theme.TextDark;
            this.lblKpi1Value.Location = new System.Drawing.Point(18, 30);
            this.lblKpi1Value.Text = "0";
            this.lblKpi1Sub.AutoSize = true;
            this.lblKpi1Sub.BackColor = System.Drawing.Color.Transparent;
            this.lblKpi1Sub.Font = new System.Drawing.Font(Theme.MetnAilesi, 8F);
            this.lblKpi1Sub.ForeColor = Theme.TextMuted;
            this.lblKpi1Sub.Location = new System.Drawing.Point(20, 68);
            this.lblKpi1Sub.Text = "—";
            this.picKpi1.BackColor = System.Drawing.Color.Transparent;
            this.picKpi1.Location = new System.Drawing.Point(244, 36);
            this.picKpi1.Size = new System.Drawing.Size(22, 22);
            this.picKpi1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picKpi1.TabStop = false;
            this.pnlKpi1.Controls.Add(this.lblKpi1Title);
            this.pnlKpi1.Controls.Add(this.lblKpi1Value);
            this.pnlKpi1.Controls.Add(this.lblKpi1Sub);
            this.pnlKpi1.Controls.Add(this.picKpi1);

            this.pnlKpi2.BackColor = Theme.Surface;
            this.pnlKpi2.Location = new System.Drawing.Point(337, 306);
            this.pnlKpi2.Name = "pnlKpi2";
            this.pnlKpi2.Size = new System.Drawing.Size(297, 92);
            this.lblKpi2Title.AutoSize = true;
            this.lblKpi2Title.BackColor = System.Drawing.Color.Transparent;
            this.lblKpi2Title.Font = new System.Drawing.Font(Theme.MetnAilesi, 7.5F, System.Drawing.FontStyle.Bold);
            this.lblKpi2Title.ForeColor = Theme.TextMuted;
            this.lblKpi2Title.Location = new System.Drawing.Point(20, 14);
            this.lblKpi2Title.Text = "OXUCULAR";
            this.lblKpi2Value.AutoSize = true;
            this.lblKpi2Value.BackColor = System.Drawing.Color.Transparent;
            this.lblKpi2Value.Font = new System.Drawing.Font(Theme.BasliqAilesi, 23F, System.Drawing.FontStyle.Bold);
            this.lblKpi2Value.ForeColor = Theme.TextDark;
            this.lblKpi2Value.Location = new System.Drawing.Point(18, 30);
            this.lblKpi2Value.Text = "0";
            this.lblKpi2Sub.AutoSize = true;
            this.lblKpi2Sub.BackColor = System.Drawing.Color.Transparent;
            this.lblKpi2Sub.Font = new System.Drawing.Font(Theme.MetnAilesi, 8F);
            this.lblKpi2Sub.ForeColor = Theme.TextMuted;
            this.lblKpi2Sub.Location = new System.Drawing.Point(20, 68);
            this.lblKpi2Sub.Text = "—";
            this.picKpi2.BackColor = System.Drawing.Color.Transparent;
            this.picKpi2.Location = new System.Drawing.Point(244, 36);
            this.picKpi2.Size = new System.Drawing.Size(22, 22);
            this.picKpi2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picKpi2.TabStop = false;
            this.pnlKpi2.Controls.Add(this.lblKpi2Title);
            this.pnlKpi2.Controls.Add(this.lblKpi2Value);
            this.pnlKpi2.Controls.Add(this.lblKpi2Sub);
            this.pnlKpi2.Controls.Add(this.picKpi2);

            this.pnlKpi3.BackColor = Theme.Surface;
            this.pnlKpi3.Location = new System.Drawing.Point(646, 306);
            this.pnlKpi3.Name = "pnlKpi3";
            this.pnlKpi3.Size = new System.Drawing.Size(297, 92);
            this.lblKpi3Title.AutoSize = true;
            this.lblKpi3Title.BackColor = System.Drawing.Color.Transparent;
            this.lblKpi3Title.Font = new System.Drawing.Font(Theme.MetnAilesi, 7.5F, System.Drawing.FontStyle.Bold);
            this.lblKpi3Title.ForeColor = Theme.TextMuted;
            this.lblKpi3Title.Location = new System.Drawing.Point(20, 14);
            this.lblKpi3Title.Text = "VERİLMİŞ KİTABLAR";
            this.lblKpi3Value.AutoSize = true;
            this.lblKpi3Value.BackColor = System.Drawing.Color.Transparent;
            this.lblKpi3Value.Font = new System.Drawing.Font(Theme.BasliqAilesi, 23F, System.Drawing.FontStyle.Bold);
            this.lblKpi3Value.ForeColor = Theme.TextDark;
            this.lblKpi3Value.Location = new System.Drawing.Point(18, 30);
            this.lblKpi3Value.Text = "0";
            this.lblKpi3Sub.AutoSize = true;
            this.lblKpi3Sub.BackColor = System.Drawing.Color.Transparent;
            this.lblKpi3Sub.Font = new System.Drawing.Font(Theme.MetnAilesi, 8F);
            this.lblKpi3Sub.ForeColor = Theme.TextMuted;
            this.lblKpi3Sub.Location = new System.Drawing.Point(20, 68);
            this.lblKpi3Sub.Text = "—";
            this.picKpi3.BackColor = System.Drawing.Color.Transparent;
            this.picKpi3.Location = new System.Drawing.Point(244, 36);
            this.picKpi3.Size = new System.Drawing.Size(22, 22);
            this.picKpi3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picKpi3.TabStop = false;
            this.pnlKpi3.Controls.Add(this.lblKpi3Title);
            this.pnlKpi3.Controls.Add(this.lblKpi3Value);
            this.pnlKpi3.Controls.Add(this.lblKpi3Sub);
            this.pnlKpi3.Controls.Add(this.picKpi3);

            this.pnlKpi4.BackColor = Theme.Surface;
            this.pnlKpi4.Location = new System.Drawing.Point(955, 306);
            this.pnlKpi4.Name = "pnlKpi4";
            this.pnlKpi4.Size = new System.Drawing.Size(297, 92);
            this.lblKpi4Title.AutoSize = true;
            this.lblKpi4Title.BackColor = System.Drawing.Color.Transparent;
            this.lblKpi4Title.Font = new System.Drawing.Font(Theme.MetnAilesi, 7.5F, System.Drawing.FontStyle.Bold);
            this.lblKpi4Title.ForeColor = Theme.TextMuted;
            this.lblKpi4Title.Location = new System.Drawing.Point(20, 14);
            this.lblKpi4Title.Text = "GECİKƏN KİTABLAR";
            this.lblKpi4Value.AutoSize = true;
            this.lblKpi4Value.BackColor = System.Drawing.Color.Transparent;
            this.lblKpi4Value.Font = new System.Drawing.Font(Theme.BasliqAilesi, 23F, System.Drawing.FontStyle.Bold);
            this.lblKpi4Value.ForeColor = Theme.TextDark;
            this.lblKpi4Value.Location = new System.Drawing.Point(18, 30);
            this.lblKpi4Value.Text = "0";
            this.lblKpi4Sub.AutoSize = true;
            this.lblKpi4Sub.BackColor = System.Drawing.Color.Transparent;
            this.lblKpi4Sub.Font = new System.Drawing.Font(Theme.MetnAilesi, 8F);
            this.lblKpi4Sub.ForeColor = Theme.TextMuted;
            this.lblKpi4Sub.Location = new System.Drawing.Point(20, 68);
            this.lblKpi4Sub.Text = "—";
            this.picKpi4.BackColor = System.Drawing.Color.Transparent;
            this.picKpi4.Location = new System.Drawing.Point(244, 36);
            this.picKpi4.Size = new System.Drawing.Size(22, 22);
            this.picKpi4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picKpi4.TabStop = false;
            this.pnlKpi4.Controls.Add(this.lblKpi4Title);
            this.pnlKpi4.Controls.Add(this.lblKpi4Value);
            this.pnlKpi4.Controls.Add(this.lblKpi4Sub);
            this.pnlKpi4.Controls.Add(this.picKpi4);

            // ============================================================
            // RƏF KARTI ("Rəfdə yenilər")
            // ============================================================
            this.pnlShelf.BackColor = Theme.Surface;
            this.pnlShelf.Location = new System.Drawing.Point(28, 410);
            this.pnlShelf.Name = "pnlShelf";
            this.pnlShelf.Size = new System.Drawing.Size(740, 190);
            this.pnlShelf.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlShelf_Paint);
            this.pnlShelf.MouseMove += new System.Windows.Forms.MouseEventHandler(this.pnlShelf_MouseMove);
            this.pnlShelf.MouseLeave += new System.EventHandler(this.pnlShelf_MouseLeave);
            this.pnlShelf.MouseClick += new System.Windows.Forms.MouseEventHandler(this.pnlShelf_MouseClick);

            this.lblShelfTitle.AutoSize = true;
            this.lblShelfTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblShelfTitle.Font = new System.Drawing.Font(Theme.BasliqAilesi, 12.5F, System.Drawing.FontStyle.Bold);
            this.lblShelfTitle.ForeColor = Theme.TextDark;
            this.lblShelfTitle.Location = new System.Drawing.Point(20, 13);
            this.lblShelfTitle.Name = "lblShelfTitle";
            this.lblShelfTitle.Text = "Rəfdə yenilər";

            this.lblShelfAlt.AutoSize = true;
            this.lblShelfAlt.BackColor = System.Drawing.Color.Transparent;
            this.lblShelfAlt.Font = new System.Drawing.Font(Theme.MetnAilesi, 8.25F);
            this.lblShelfAlt.ForeColor = Theme.TextMuted;
            this.lblShelfAlt.Location = new System.Drawing.Point(150, 21);
            this.lblShelfAlt.Name = "lblShelfAlt";
            this.lblShelfAlt.Text = "Ən çox oxunan kitablar";

            this.btnShelfHamisi.BackColor = Theme.Surface;
            this.btnShelfHamisi.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnShelfHamisi.FlatAppearance.BorderSize = 0;
            this.btnShelfHamisi.FlatAppearance.MouseDownBackColor = Theme.PrimarySoft;
            this.btnShelfHamisi.FlatAppearance.MouseOverBackColor = Theme.PrimarySoft;
            this.btnShelfHamisi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnShelfHamisi.Font = new System.Drawing.Font(Theme.MetnAilesi, 8.5F, System.Drawing.FontStyle.Bold);
            this.btnShelfHamisi.ForeColor = Theme.PrimaryText;
            this.btnShelfHamisi.Location = new System.Drawing.Point(650, 13);
            this.btnShelfHamisi.Name = "btnShelfHamisi";
            this.btnShelfHamisi.Size = new System.Drawing.Size(72, 26);
            this.btnShelfHamisi.TabStop = false;
            this.btnShelfHamisi.Text = "Hamısı →";
            this.btnShelfHamisi.UseVisualStyleBackColor = false;
            this.btnShelfHamisi.Click += new System.EventHandler(this.btnHeroKitablar_Click);

            this.pnlShelf.Controls.Add(this.lblShelfTitle);
            this.pnlShelf.Controls.Add(this.lblShelfAlt);
            this.pnlShelf.Controls.Add(this.btnShelfHamisi);

            // ============================================================
            // SON VERİLİŞLƏR KARTI
            // ============================================================
            this.pnlLoans.BackColor = Theme.Surface;
            this.pnlLoans.Location = new System.Drawing.Point(28, 612);
            this.pnlLoans.Name = "pnlLoans";
            this.pnlLoans.Size = new System.Drawing.Size(740, 176);
            this.pnlLoans.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlLoans_Paint);

            this.lblLoansTitle.AutoSize = true;
            this.lblLoansTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblLoansTitle.Font = new System.Drawing.Font(Theme.BasliqAilesi, 12.5F, System.Drawing.FontStyle.Bold);
            this.lblLoansTitle.ForeColor = Theme.TextDark;
            this.lblLoansTitle.Location = new System.Drawing.Point(20, 13);
            this.lblLoansTitle.Name = "lblLoansTitle";
            this.lblLoansTitle.Text = "Son verilişlər";

            this.btnLoansHamisi.BackColor = Theme.Surface;
            this.btnLoansHamisi.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLoansHamisi.FlatAppearance.BorderSize = 0;
            this.btnLoansHamisi.FlatAppearance.MouseDownBackColor = Theme.PrimarySoft;
            this.btnLoansHamisi.FlatAppearance.MouseOverBackColor = Theme.PrimarySoft;
            this.btnLoansHamisi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLoansHamisi.Font = new System.Drawing.Font(Theme.MetnAilesi, 8.5F, System.Drawing.FontStyle.Bold);
            this.btnLoansHamisi.ForeColor = Theme.PrimaryText;
            this.btnLoansHamisi.Location = new System.Drawing.Point(646, 13);
            this.btnLoansHamisi.Name = "btnLoansHamisi";
            this.btnLoansHamisi.Size = new System.Drawing.Size(76, 26);
            this.btnLoansHamisi.TabStop = false;
            this.btnLoansHamisi.Text = "Jurnal →";
            this.btnLoansHamisi.UseVisualStyleBackColor = false;
            this.btnLoansHamisi.Click += new System.EventHandler(this.btnHeroVer_Click);

            this.pnlLoans.Controls.Add(this.lblLoansTitle);
            this.pnlLoans.Controls.Add(this.btnLoansHamisi);

            // ============================================================
            // QAYTARILMALI KARTI
            // ============================================================
            this.pnlDue.BackColor = Theme.Surface;
            this.pnlDue.Location = new System.Drawing.Point(780, 410);
            this.pnlDue.Name = "pnlDue";
            this.pnlDue.Size = new System.Drawing.Size(472, 190);
            this.pnlDue.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlDue_Paint);

            this.lblDueTitle.AutoSize = true;
            this.lblDueTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblDueTitle.Font = new System.Drawing.Font(Theme.BasliqAilesi, 12.5F, System.Drawing.FontStyle.Bold);
            this.lblDueTitle.ForeColor = Theme.TextDark;
            this.lblDueTitle.Location = new System.Drawing.Point(20, 13);
            this.lblDueTitle.Name = "lblDueTitle";
            this.lblDueTitle.Text = "Qaytarılmalı olanlar";

            this.lblDueAlt.AutoSize = true;
            this.lblDueAlt.BackColor = System.Drawing.Color.Transparent;
            this.lblDueAlt.Font = new System.Drawing.Font(Theme.MetnAilesi, 8.25F);
            this.lblDueAlt.ForeColor = Theme.TextMuted;
            this.lblDueAlt.Location = new System.Drawing.Point(20, 37);
            this.lblDueAlt.Name = "lblDueAlt";
            this.lblDueAlt.Text = "Qaytarma tarixi ən yaxın olan aktiv verilişlər";

            this.pnlDue.Controls.Add(this.lblDueTitle);
            this.pnlDue.Controls.Add(this.lblDueAlt);

            // ============================================================
            // SÜRƏTLİ ƏMRLƏR KARTI
            // ============================================================
            this.pnlQuick.BackColor = Theme.Surface;
            this.pnlQuick.Location = new System.Drawing.Point(780, 612);
            this.pnlQuick.Name = "pnlQuick";
            this.pnlQuick.Size = new System.Drawing.Size(472, 176);

            this.lblQuickTitle.AutoSize = true;
            this.lblQuickTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblQuickTitle.Font = new System.Drawing.Font(Theme.BasliqAilesi, 12.5F, System.Drawing.FontStyle.Bold);
            this.lblQuickTitle.ForeColor = Theme.TextDark;
            this.lblQuickTitle.Location = new System.Drawing.Point(20, 13);
            this.lblQuickTitle.Name = "lblQuickTitle";
            this.lblQuickTitle.Text = "Sürətli əmrlər";

            this.btnPaneliYenile.BackColor = Theme.Surface;
            this.btnPaneliYenile.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPaneliYenile.FlatAppearance.BorderSize = 0;
            this.btnPaneliYenile.FlatAppearance.MouseDownBackColor = Theme.SoftGrayBg;
            this.btnPaneliYenile.FlatAppearance.MouseOverBackColor = Theme.SoftGrayBg;
            this.btnPaneliYenile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPaneliYenile.Font = new System.Drawing.Font(Theme.MetnAilesi, 8.25F, System.Drawing.FontStyle.Bold);
            this.btnPaneliYenile.ForeColor = Theme.TextMuted;
            this.btnPaneliYenile.Location = new System.Drawing.Point(352, 13);
            this.btnPaneliYenile.Name = "btnPaneliYenile";
            this.btnPaneliYenile.Size = new System.Drawing.Size(100, 26);
            this.btnPaneliYenile.TabStop = false;
            this.btnPaneliYenile.Text = "⟳  Yenilə";
            this.btnPaneliYenile.UseVisualStyleBackColor = false;
            this.btnPaneliYenile.Click += new System.EventHandler(this.btnPaneliYenile_Click);

            this.btnQuickVer.BackColor = Theme.PrimarySoft;
            this.btnQuickVer.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnQuickVer.FlatAppearance.BorderSize = 0;
            this.btnQuickVer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQuickVer.Font = new System.Drawing.Font(Theme.MetnAilesi, 9F, System.Drawing.FontStyle.Bold);
            this.btnQuickVer.ForeColor = Theme.PrimaryText;
            this.btnQuickVer.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnQuickVer.Location = new System.Drawing.Point(20, 52);
            this.btnQuickVer.Name = "btnQuickVer";
            this.btnQuickVer.Padding = new System.Windows.Forms.Padding(14, 0, 0, 0);
            this.btnQuickVer.Size = new System.Drawing.Size(210, 50);
            this.btnQuickVer.TabIndex = 0;
            this.btnQuickVer.Text = "Kitab ver";
            this.btnQuickVer.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnQuickVer.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnQuickVer.UseVisualStyleBackColor = false;
            this.btnQuickVer.Click += new System.EventHandler(this.btnHeroVer_Click);

            this.btnQuickOxucu.BackColor = Theme.BlueSoft;
            this.btnQuickOxucu.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnQuickOxucu.FlatAppearance.BorderSize = 0;
            this.btnQuickOxucu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQuickOxucu.Font = new System.Drawing.Font(Theme.MetnAilesi, 9F, System.Drawing.FontStyle.Bold);
            this.btnQuickOxucu.ForeColor = Theme.BlueText;
            this.btnQuickOxucu.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnQuickOxucu.Location = new System.Drawing.Point(242, 52);
            this.btnQuickOxucu.Name = "btnQuickOxucu";
            this.btnQuickOxucu.Padding = new System.Windows.Forms.Padding(14, 0, 0, 0);
            this.btnQuickOxucu.Size = new System.Drawing.Size(210, 50);
            this.btnQuickOxucu.TabIndex = 1;
            this.btnQuickOxucu.Text = "Oxucu əlavə et";
            this.btnQuickOxucu.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnQuickOxucu.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnQuickOxucu.UseVisualStyleBackColor = false;
            this.btnQuickOxucu.Click += new System.EventHandler(this.btnQuickOxucu_Click);

            this.btnQuickHesabat.BackColor = Theme.AccentSoft;
            this.btnQuickHesabat.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnQuickHesabat.FlatAppearance.BorderSize = 0;
            this.btnQuickHesabat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQuickHesabat.Font = new System.Drawing.Font(Theme.MetnAilesi, 9F, System.Drawing.FontStyle.Bold);
            this.btnQuickHesabat.ForeColor = Theme.AccentDark;
            this.btnQuickHesabat.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnQuickHesabat.Location = new System.Drawing.Point(20, 110);
            this.btnQuickHesabat.Name = "btnQuickHesabat";
            this.btnQuickHesabat.Padding = new System.Windows.Forms.Padding(14, 0, 0, 0);
            this.btnQuickHesabat.Size = new System.Drawing.Size(210, 50);
            this.btnQuickHesabat.TabIndex = 2;
            this.btnQuickHesabat.Text = "Hesabatlar";
            this.btnQuickHesabat.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnQuickHesabat.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnQuickHesabat.UseVisualStyleBackColor = false;
            this.btnQuickHesabat.Click += new System.EventHandler(this.btnQuickHesabat_Click);

            this.btnQuickYedek.BackColor = Theme.SoftGrayBg;
            this.btnQuickYedek.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnQuickYedek.FlatAppearance.BorderSize = 0;
            this.btnQuickYedek.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQuickYedek.Font = new System.Drawing.Font(Theme.MetnAilesi, 9F, System.Drawing.FontStyle.Bold);
            this.btnQuickYedek.ForeColor = Theme.SoftGrayText;
            this.btnQuickYedek.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnQuickYedek.Location = new System.Drawing.Point(242, 110);
            this.btnQuickYedek.Name = "btnQuickYedek";
            this.btnQuickYedek.Padding = new System.Windows.Forms.Padding(14, 0, 0, 0);
            this.btnQuickYedek.Size = new System.Drawing.Size(210, 50);
            this.btnQuickYedek.TabIndex = 3;
            this.btnQuickYedek.Text = "Yedək al";
            this.btnQuickYedek.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnQuickYedek.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnQuickYedek.UseVisualStyleBackColor = false;
            this.btnQuickYedek.Click += new System.EventHandler(this.btnQuickYedek_Click);

            this.pnlQuick.Controls.Add(this.lblQuickTitle);
            this.pnlQuick.Controls.Add(this.btnPaneliYenile);
            this.pnlQuick.Controls.Add(this.btnQuickVer);
            this.pnlQuick.Controls.Add(this.btnQuickOxucu);
            this.pnlQuick.Controls.Add(this.btnQuickHesabat);
            this.pnlQuick.Controls.Add(this.btnQuickYedek);

            // ============================================================
            // TAYMER
            // ============================================================
            this.timerSaat.Interval = 1000;
            this.timerSaat.Tick += new System.EventHandler(this.timerSaat_Tick);

            // ============================================================
            // FORMA ƏLAVƏ ET
            // ============================================================
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.lblPageTitle);
            this.Controls.Add(this.lblSaat);
            this.Controls.Add(this.pnlHero);
            this.Controls.Add(this.pnlKpi1);
            this.Controls.Add(this.pnlKpi2);
            this.Controls.Add(this.pnlKpi3);
            this.Controls.Add(this.pnlKpi4);
            this.Controls.Add(this.pnlShelf);
            this.Controls.Add(this.pnlLoans);
            this.Controls.Add(this.pnlDue);
            this.Controls.Add(this.pnlQuick);
        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.PictureBox picLogo;
        private System.Windows.Forms.Label lblBrand;
        private System.Windows.Forms.Label lblBrandAlt;
        private System.Windows.Forms.Button btnNavPanel;
        private System.Windows.Forms.Button btnNavKitablar;
        private System.Windows.Forms.Button btnNavOxucular;
        private System.Windows.Forms.Button btnNavVerilisler;
        private System.Windows.Forms.Button btnNavHesabatlar;
        private System.Windows.Forms.Button btnNavHaqqinda;
        private System.Windows.Forms.Panel pnlAvatar;
        private System.Windows.Forms.Label lblUser;
        private System.Windows.Forms.Label lblRole;
        private System.Windows.Forms.Button btnCixis;
        private System.Windows.Forms.Label lblPageTitle;
        private System.Windows.Forms.Label lblSaat;
        private System.Windows.Forms.Panel pnlHero;
        private System.Windows.Forms.Label lblHeroKicker;
        private System.Windows.Forms.Label lblHeroTitle;
        private System.Windows.Forms.Label lblHeroAlt;
        private System.Windows.Forms.Button btnHeroKitablar;
        private System.Windows.Forms.Button btnHeroVer;
        private System.Windows.Forms.Panel pnlKpi1;
        private System.Windows.Forms.Label lblKpi1Title;
        private System.Windows.Forms.Label lblKpi1Value;
        private System.Windows.Forms.Label lblKpi1Sub;
        private System.Windows.Forms.PictureBox picKpi1;
        private System.Windows.Forms.Panel pnlKpi2;
        private System.Windows.Forms.Label lblKpi2Title;
        private System.Windows.Forms.Label lblKpi2Value;
        private System.Windows.Forms.Label lblKpi2Sub;
        private System.Windows.Forms.PictureBox picKpi2;
        private System.Windows.Forms.Panel pnlKpi3;
        private System.Windows.Forms.Label lblKpi3Title;
        private System.Windows.Forms.Label lblKpi3Value;
        private System.Windows.Forms.Label lblKpi3Sub;
        private System.Windows.Forms.PictureBox picKpi3;
        private System.Windows.Forms.Panel pnlKpi4;
        private System.Windows.Forms.Label lblKpi4Title;
        private System.Windows.Forms.Label lblKpi4Value;
        private System.Windows.Forms.Label lblKpi4Sub;
        private System.Windows.Forms.PictureBox picKpi4;
        private System.Windows.Forms.Panel pnlShelf;
        private System.Windows.Forms.Label lblShelfTitle;
        private System.Windows.Forms.Label lblShelfAlt;
        private System.Windows.Forms.Button btnShelfHamisi;
        private System.Windows.Forms.Panel pnlLoans;
        private System.Windows.Forms.Label lblLoansTitle;
        private System.Windows.Forms.Button btnLoansHamisi;
        private System.Windows.Forms.Panel pnlDue;
        private System.Windows.Forms.Label lblDueTitle;
        private System.Windows.Forms.Label lblDueAlt;
        private System.Windows.Forms.Panel pnlQuick;
        private System.Windows.Forms.Label lblQuickTitle;
        private System.Windows.Forms.Button btnPaneliYenile;
        private System.Windows.Forms.Button btnQuickVer;
        private System.Windows.Forms.Button btnQuickOxucu;
        private System.Windows.Forms.Button btnQuickHesabat;
        private System.Windows.Forms.Button btnQuickYedek;
        private System.Windows.Forms.Timer timerSaat;
    }
}
