namespace ElektronKitabxanaSistemi
{
    partial class LoginForm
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
            this.pnlCard = new System.Windows.Forms.Panel();
            this.pnlBrand = new System.Windows.Forms.Panel();
            this.picBrandLogo = new System.Windows.Forms.PictureBox();
            this.lblBrandTop = new System.Windows.Forms.Label();
            this.lblBrandTitle = new System.Windows.Forms.Label();
            this.lblBrandQuote = new System.Windows.Forms.Label();
            this.lblBrandAlt = new System.Windows.Forms.Label();
            this.lblBasliq = new System.Windows.Forms.Label();
            this.lblAlt = new System.Windows.Forms.Label();
            this.lblUser = new System.Windows.Forms.Label();
            this.pnlUser = new System.Windows.Forms.Panel();
            this.picUser = new System.Windows.Forms.PictureBox();
            this.txtUser = new System.Windows.Forms.TextBox();
            this.lblPass = new System.Windows.Forms.Label();
            this.pnlPass = new System.Windows.Forms.Panel();
            this.picPass = new System.Windows.Forms.PictureBox();
            this.txtPass = new System.Windows.Forms.TextBox();
            this.chkGoster = new System.Windows.Forms.CheckBox();
            this.lblXeta = new System.Windows.Forms.Label();
            this.btnLogin = new System.Windows.Forms.Button();
            this.pnlDemo = new System.Windows.Forms.Panel();
            this.lblDemo = new System.Windows.Forms.Label();
            this.btnBagla = new System.Windows.Forms.Button();
            this.lblFooter = new System.Windows.Forms.Label();
            this.lblVersion = new System.Windows.Forms.Label();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);

            // ---------- Pəncərə ----------
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = Theme.Bg;
            this.ClientSize = new System.Drawing.Size(880, 580);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.KeyPreview = true;
            this.Name = "LoginForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Elektron Kitabxana Sistemi — Giriş";
            this.AcceptButton = this.btnLogin;
            this.Load += new System.EventHandler(this.LoginForm_Load);
            this.Paint += new System.Windows.Forms.PaintEventHandler(this.LoginForm_Paint);
            this.MouseDown += new System.Windows.Forms.MouseEventHandler(this.LoginForm_MouseDown);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.LoginForm_KeyDown);

            // ---------- Mərkəzi "oxucu bileti" kartı ----------
            this.pnlCard.BackColor = Theme.Surface;
            this.pnlCard.Location = new System.Drawing.Point(56, 48);
            this.pnlCard.Name = "pnlCard";
            this.pnlCard.Size = new System.Drawing.Size(768, 484);
            this.pnlCard.MouseDown += new System.Windows.Forms.MouseEventHandler(this.LoginForm_MouseDown);

            // ---------- Sol tünd yaşıl brend paneli ----------
            this.pnlBrand.BackColor = Theme.SidebarBg;
            this.pnlBrand.Location = new System.Drawing.Point(0, 0);
            this.pnlBrand.Name = "pnlBrand";
            this.pnlBrand.Size = new System.Drawing.Size(286, 484);
            this.pnlBrand.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlBrand_Paint);
            this.pnlBrand.MouseDown += new System.Windows.Forms.MouseEventHandler(this.LoginForm_MouseDown);

            this.picBrandLogo.BackColor = System.Drawing.Color.Transparent;
            this.picBrandLogo.Location = new System.Drawing.Point(95, 42);
            this.picBrandLogo.Name = "picBrandLogo";
            this.picBrandLogo.Size = new System.Drawing.Size(96, 96);
            this.picBrandLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picBrandLogo.TabStop = false;
            this.picBrandLogo.MouseDown += new System.Windows.Forms.MouseEventHandler(this.LoginForm_MouseDown);

            this.lblBrandTop.AutoSize = true;
            this.lblBrandTop.BackColor = System.Drawing.Color.Transparent;
            this.lblBrandTop.Font = new System.Drawing.Font(Theme.MetnAilesi, 7.5F, System.Drawing.FontStyle.Bold);
            this.lblBrandTop.ForeColor = Theme.Gold;
            this.lblBrandTop.Location = new System.Drawing.Point(60, 154);
            this.lblBrandTop.Name = "lblBrandTop";
            this.lblBrandTop.Text = "RƏQƏMSAL KİTABXANA";
            this.lblBrandTop.MouseDown += new System.Windows.Forms.MouseEventHandler(this.LoginForm_MouseDown);

            this.lblBrandTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblBrandTitle.Font = new System.Drawing.Font(Theme.BasliqAilesi, 21F, System.Drawing.FontStyle.Bold);
            this.lblBrandTitle.ForeColor = Theme.SidebarText;
            this.lblBrandTitle.Location = new System.Drawing.Point(20, 174);
            this.lblBrandTitle.Name = "lblBrandTitle";
            this.lblBrandTitle.Size = new System.Drawing.Size(246, 62);
            this.lblBrandTitle.Text = "Elektron\r\nKitabxana";
            this.lblBrandTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblBrandTitle.MouseDown += new System.Windows.Forms.MouseEventHandler(this.LoginForm_MouseDown);

            this.lblBrandQuote.BackColor = System.Drawing.Color.Transparent;
            this.lblBrandQuote.Font = new System.Drawing.Font(Theme.BasliqAilesi, 10.5F, System.Drawing.FontStyle.Italic);
            this.lblBrandQuote.ForeColor = Theme.SidebarMuted;
            this.lblBrandQuote.Location = new System.Drawing.Point(28, 242);
            this.lblBrandQuote.Name = "lblBrandQuote";
            this.lblBrandQuote.Size = new System.Drawing.Size(230, 22);
            this.lblBrandQuote.Text = "Hər kitab yeni bir qapıdır.";
            this.lblBrandQuote.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblBrandQuote.MouseDown += new System.Windows.Forms.MouseEventHandler(this.LoginForm_MouseDown);

            this.lblBrandAlt.BackColor = System.Drawing.Color.Transparent;
            this.lblBrandAlt.Font = new System.Drawing.Font(Theme.MetnAilesi, 8.25F);
            this.lblBrandAlt.ForeColor = Theme.SidebarMuted;
            this.lblBrandAlt.Location = new System.Drawing.Point(24, 418);
            this.lblBrandAlt.Name = "lblBrandAlt";
            this.lblBrandAlt.Size = new System.Drawing.Size(238, 20);
            this.lblBrandAlt.Text = "Kitabxanaçı giriş paneli";
            this.lblBrandAlt.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblBrandAlt.MouseDown += new System.Windows.Forms.MouseEventHandler(this.LoginForm_MouseDown);

            this.pnlBrand.Controls.Add(this.picBrandLogo);
            this.pnlBrand.Controls.Add(this.lblBrandTop);
            this.pnlBrand.Controls.Add(this.lblBrandTitle);
            this.pnlBrand.Controls.Add(this.lblBrandQuote);
            this.pnlBrand.Controls.Add(this.lblBrandAlt);

            // ---------- Sağ forma sahəsi ----------
            this.lblBasliq.AutoSize = true;
            this.lblBasliq.BackColor = System.Drawing.Color.Transparent;
            this.lblBasliq.Font = new System.Drawing.Font(Theme.BasliqAilesi, 20F, System.Drawing.FontStyle.Bold);
            this.lblBasliq.ForeColor = Theme.TextDark;
            this.lblBasliq.Location = new System.Drawing.Point(324, 48);
            this.lblBasliq.Name = "lblBasliq";
            this.lblBasliq.Text = "Xoş gəlmisiniz";
            this.lblBasliq.MouseDown += new System.Windows.Forms.MouseEventHandler(this.LoginForm_MouseDown);

            this.lblAlt.AutoSize = true;
            this.lblAlt.BackColor = System.Drawing.Color.Transparent;
            this.lblAlt.Font = new System.Drawing.Font(Theme.MetnAilesi, 9F);
            this.lblAlt.ForeColor = Theme.TextMuted;
            this.lblAlt.Location = new System.Drawing.Point(327, 96);
            this.lblAlt.Name = "lblAlt";
            this.lblAlt.Text = "Davam etmək üçün hesabınıza daxil olun";
            this.lblAlt.MouseDown += new System.Windows.Forms.MouseEventHandler(this.LoginForm_MouseDown);

            this.lblUser.AutoSize = true;
            this.lblUser.BackColor = System.Drawing.Color.Transparent;
            this.lblUser.Font = new System.Drawing.Font(Theme.MetnAilesi, 8.5F, System.Drawing.FontStyle.Bold);
            this.lblUser.ForeColor = Theme.TextSoft;
            this.lblUser.Location = new System.Drawing.Point(327, 138);
            this.lblUser.Name = "lblUser";
            this.lblUser.Text = "İstifadəçi adı";

            this.pnlUser.BackColor = Theme.InputBg;
            this.pnlUser.Location = new System.Drawing.Point(326, 158);
            this.pnlUser.Name = "pnlUser";
            this.pnlUser.Size = new System.Drawing.Size(400, 46);
            this.pnlUser.Paint += new System.Windows.Forms.PaintEventHandler(this.GirisQutusu_Paint);
            this.pnlUser.Click += new System.EventHandler(this.pnlUser_Click);

            this.picUser.BackColor = System.Drawing.Color.Transparent;
            this.picUser.Location = new System.Drawing.Point(13, 13);
            this.picUser.Name = "picUser";
            this.picUser.Size = new System.Drawing.Size(20, 20);
            this.picUser.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.picUser.TabStop = false;
            this.picUser.Click += new System.EventHandler(this.pnlUser_Click);

            this.txtUser.BackColor = Theme.InputBg;
            this.txtUser.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtUser.Font = new System.Drawing.Font(Theme.MetnAilesi, 10.5F);
            this.txtUser.ForeColor = Theme.TextDark;
            this.txtUser.Location = new System.Drawing.Point(42, 13);
            this.txtUser.MaxLength = 50;
            this.txtUser.Name = "txtUser";
            this.txtUser.Size = new System.Drawing.Size(340, 20);
            this.txtUser.Enter += new System.EventHandler(this.GirisQutusu_Fokus);
            this.txtUser.Leave += new System.EventHandler(this.GirisQutusu_Fokus);

            this.pnlUser.Controls.Add(this.picUser);
            this.pnlUser.Controls.Add(this.txtUser);

            this.lblPass.AutoSize = true;
            this.lblPass.BackColor = System.Drawing.Color.Transparent;
            this.lblPass.Font = new System.Drawing.Font(Theme.MetnAilesi, 8.5F, System.Drawing.FontStyle.Bold);
            this.lblPass.ForeColor = Theme.TextSoft;
            this.lblPass.Location = new System.Drawing.Point(327, 218);
            this.lblPass.Name = "lblPass";
            this.lblPass.Text = "Şifrə";

            this.pnlPass.BackColor = Theme.InputBg;
            this.pnlPass.Location = new System.Drawing.Point(326, 238);
            this.pnlPass.Name = "pnlPass";
            this.pnlPass.Size = new System.Drawing.Size(400, 46);
            this.pnlPass.Paint += new System.Windows.Forms.PaintEventHandler(this.GirisQutusu_Paint);
            this.pnlPass.Click += new System.EventHandler(this.pnlPass_Click);

            this.picPass.BackColor = System.Drawing.Color.Transparent;
            this.picPass.Location = new System.Drawing.Point(13, 13);
            this.picPass.Name = "picPass";
            this.picPass.Size = new System.Drawing.Size(20, 20);
            this.picPass.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.picPass.TabStop = false;
            this.picPass.Click += new System.EventHandler(this.pnlPass_Click);

            this.txtPass.BackColor = Theme.InputBg;
            this.txtPass.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtPass.Font = new System.Drawing.Font(Theme.MetnAilesi, 10.5F);
            this.txtPass.ForeColor = Theme.TextDark;
            this.txtPass.Location = new System.Drawing.Point(42, 13);
            this.txtPass.MaxLength = 50;
            this.txtPass.Name = "txtPass";
            this.txtPass.Size = new System.Drawing.Size(340, 20);
            this.txtPass.UseSystemPasswordChar = true;
            this.txtPass.Enter += new System.EventHandler(this.GirisQutusu_Fokus);
            this.txtPass.Leave += new System.EventHandler(this.GirisQutusu_Fokus);

            this.pnlPass.Controls.Add(this.picPass);
            this.pnlPass.Controls.Add(this.txtPass);

            this.chkGoster.AutoSize = true;
            this.chkGoster.BackColor = System.Drawing.Color.Transparent;
            this.chkGoster.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkGoster.Font = new System.Drawing.Font(Theme.MetnAilesi, 9F);
            this.chkGoster.ForeColor = Theme.TextSoft;
            this.chkGoster.Location = new System.Drawing.Point(326, 296);
            this.chkGoster.Name = "chkGoster";
            this.chkGoster.Text = "Şifrəni göstər";
            this.chkGoster.UseVisualStyleBackColor = false;
            this.chkGoster.CheckedChanged += new System.EventHandler(this.chkGoster_CheckedChanged);

            this.lblXeta.AutoSize = false;
            this.lblXeta.BackColor = System.Drawing.Color.Transparent;
            this.lblXeta.Font = new System.Drawing.Font(Theme.MetnAilesi, 8.75F);
            this.lblXeta.ForeColor = Theme.Danger;
            this.lblXeta.Location = new System.Drawing.Point(326, 322);
            this.lblXeta.Name = "lblXeta";
            this.lblXeta.Size = new System.Drawing.Size(400, 18);
            this.lblXeta.Text = "";
            this.lblXeta.Visible = false;

            this.btnLogin.BackColor = Theme.Primary;
            this.btnLogin.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogin.FlatAppearance.BorderSize = 0;
            this.btnLogin.FlatAppearance.MouseDownBackColor = Theme.PrimaryDark;
            this.btnLogin.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(15, 114, 82);
            this.btnLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogin.Font = new System.Drawing.Font(Theme.MetnAilesi, 10F, System.Drawing.FontStyle.Bold);
            this.btnLogin.ForeColor = System.Drawing.Color.White;
            this.btnLogin.Location = new System.Drawing.Point(326, 346);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new System.Drawing.Size(400, 46);
            this.btnLogin.Text = "DAXİL OL";
            this.btnLogin.UseVisualStyleBackColor = false;
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);

            this.pnlDemo.BackColor = Theme.PrimarySoft;
            this.pnlDemo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pnlDemo.Location = new System.Drawing.Point(326, 408);
            this.pnlDemo.Name = "pnlDemo";
            this.pnlDemo.Size = new System.Drawing.Size(400, 40);
            this.pnlDemo.Click += new System.EventHandler(this.pnlDemo_Click);

            this.lblDemo.BackColor = System.Drawing.Color.Transparent;
            this.lblDemo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblDemo.Font = new System.Drawing.Font(Theme.MetnAilesi, 8.75F);
            this.lblDemo.ForeColor = Theme.PrimaryDark;
            this.lblDemo.Location = new System.Drawing.Point(0, 0);
            this.lblDemo.Name = "lblDemo";
            this.lblDemo.Size = new System.Drawing.Size(400, 40);
            this.lblDemo.Text = "Demo giriş:  admin / 1234  ·  kliklə doldur";
            this.lblDemo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblDemo.Click += new System.EventHandler(this.pnlDemo_Click);

            this.pnlDemo.Controls.Add(this.lblDemo);

            this.pnlCard.Controls.Add(this.pnlBrand);
            this.pnlCard.Controls.Add(this.lblBasliq);
            this.pnlCard.Controls.Add(this.lblAlt);
            this.pnlCard.Controls.Add(this.lblUser);
            this.pnlCard.Controls.Add(this.pnlUser);
            this.pnlCard.Controls.Add(this.lblPass);
            this.pnlCard.Controls.Add(this.pnlPass);
            this.pnlCard.Controls.Add(this.chkGoster);
            this.pnlCard.Controls.Add(this.lblXeta);
            this.pnlCard.Controls.Add(this.btnLogin);
            this.pnlCard.Controls.Add(this.pnlDemo);

            // ---------- Bağlama və alt yazılar ----------
            this.btnBagla.BackColor = Theme.Bg;
            this.btnBagla.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBagla.FlatAppearance.BorderSize = 0;
            this.btnBagla.FlatAppearance.MouseDownBackColor = Theme.DangerSoft;
            this.btnBagla.FlatAppearance.MouseOverBackColor = Theme.DangerSoft;
            this.btnBagla.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBagla.Font = new System.Drawing.Font(Theme.MetnAilesi, 10.5F, System.Drawing.FontStyle.Bold);
            this.btnBagla.ForeColor = Theme.TextMuted;
            this.btnBagla.Location = new System.Drawing.Point(838, 10);
            this.btnBagla.Name = "btnBagla";
            this.btnBagla.Size = new System.Drawing.Size(32, 30);
            this.btnBagla.TabStop = false;
            this.btnBagla.Text = "✕";
            this.btnBagla.UseVisualStyleBackColor = false;
            this.btnBagla.Click += new System.EventHandler(this.btnBagla_Click);
            this.btnBagla.MouseEnter += new System.EventHandler(this.btnBagla_MouseEnter);
            this.btnBagla.MouseLeave += new System.EventHandler(this.btnBagla_MouseLeave);

            this.lblFooter.AutoSize = true;
            this.lblFooter.BackColor = System.Drawing.Color.Transparent;
            this.lblFooter.Font = new System.Drawing.Font(Theme.MetnAilesi, 8F);
            this.lblFooter.ForeColor = Theme.TextMuted;
            this.lblFooter.Location = new System.Drawing.Point(58, 548);
            this.lblFooter.Name = "lblFooter";
            this.lblFooter.Text = "© 2026 Elektron Kitabxana Sistemi";

            this.lblVersion.BackColor = System.Drawing.Color.Transparent;
            this.lblVersion.Font = new System.Drawing.Font(Theme.MetnAilesi, 8F);
            this.lblVersion.ForeColor = Theme.TextMuted;
            this.lblVersion.Location = new System.Drawing.Point(660, 548);
            this.lblVersion.Name = "lblVersion";
            this.lblVersion.Size = new System.Drawing.Size(162, 16);
            this.lblVersion.Text = "v1.0 · Emerald Shelf";
            this.lblVersion.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            this.errorProvider1.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.errorProvider1.ContainerControl = this;

            this.Controls.Add(this.pnlCard);
            this.Controls.Add(this.btnBagla);
            this.Controls.Add(this.lblFooter);
            this.Controls.Add(this.lblVersion);
        }

        #endregion

        private System.Windows.Forms.Panel pnlCard;
        private System.Windows.Forms.Panel pnlBrand;
        private System.Windows.Forms.PictureBox picBrandLogo;
        private System.Windows.Forms.Label lblBrandTop;
        private System.Windows.Forms.Label lblBrandTitle;
        private System.Windows.Forms.Label lblBrandQuote;
        private System.Windows.Forms.Label lblBrandAlt;
        private System.Windows.Forms.Label lblBasliq;
        private System.Windows.Forms.Label lblAlt;
        private System.Windows.Forms.Label lblUser;
        private System.Windows.Forms.Panel pnlUser;
        private System.Windows.Forms.PictureBox picUser;
        private System.Windows.Forms.TextBox txtUser;
        private System.Windows.Forms.Label lblPass;
        private System.Windows.Forms.Panel pnlPass;
        private System.Windows.Forms.PictureBox picPass;
        private System.Windows.Forms.TextBox txtPass;
        private System.Windows.Forms.CheckBox chkGoster;
        private System.Windows.Forms.Label lblXeta;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.Panel pnlDemo;
        private System.Windows.Forms.Label lblDemo;
        private System.Windows.Forms.Button btnBagla;
        private System.Windows.Forms.Label lblFooter;
        private System.Windows.Forms.Label lblVersion;
        private System.Windows.Forms.ErrorProvider errorProvider1;
    }
}
