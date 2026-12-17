using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Media;
using System.Windows.Forms;

namespace ElektronKitabxanaSistemi
{
    /// <summary>
    /// Çərçivəsiz, yumru künclü giriş pəncərəsi (880x580) — "Emerald Shelf" üslubu:
    /// perqament fon üzərində üzən ağ "oxucu bileti" kartı. Sol tərəfdə tünd meşə yaşılı
    /// brend paneli (loqo, serif başlıq, qızılı kitab rəfi dekoru), sağ tərəfdə
    /// "Xoş gəlmisiniz" başlığı, ikonlu giriş sahələri, "Şifrəni göstər" və demo çipi.
    /// </summary>
    public partial class LoginForm : Form
    {
        private bool xetaUser = false;
        private bool xetaPass = false;

        public LoginForm()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            picBrandLogo.Image = Theme.Sekil("logo.png");
            picUser.Image = Theme.IkonRengi("menu_readers.png", Theme.TextMuted, 18);
            picPass.Image = Theme.IkonRengi("menu_about.png", Theme.TextMuted, 18);

            Theme.Cerceve(this, 22);
            Theme.KartCerceve(pnlCard, 20);
            Theme.Yuvarla(pnlDemo, 10);
            Theme.Yuvarla(btnLogin, 12);
            Theme.Yuvarla(btnBagla, 8);

            // Sol brend panelinin yalnız sol küncləri yumrulaşdırılır
            var kohne = pnlBrand.Region;
            pnlBrand.Region = new Region(Theme.SolYuvarlaqYol(new Rectangle(0, 0, pnlBrand.Width, pnlBrand.Height), 20));
            if (kohne != null) kohne.Dispose();

            Theme.CiftBufer(pnlCard);
            Theme.CiftBufer(pnlBrand);

            txtUser.Focus();
        }

        // ===================== PƏNCƏRƏNİN SÜRÜKLƏNMƏSİ =====================
        private void LoginForm_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left) Theme.PencereSurukle(this);
        }

        private void LoginForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape) this.Close();
        }

        private void btnBagla_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void btnBagla_MouseEnter(object sender, EventArgs e)
        {
            btnBagla.BackColor = Theme.DangerSoft;
            btnBagla.ForeColor = Theme.Danger;
        }

        private void btnBagla_MouseLeave(object sender, EventArgs e)
        {
            btnBagla.BackColor = Theme.Bg;
            btnBagla.ForeColor = Theme.TextMuted;
        }

        // ===================== FONUN ÇƏKİLMƏSİ (GDI+) =====================
        private void LoginForm_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            int w = this.ClientSize.Width;
            int h = this.ClientSize.Height;

            // Perqament fon
            g.Clear(Theme.Bg);

            // Dekorativ açıq yaşıl halqalar (sağ üst və sol alt)
            using (var q = new Pen(Color.FromArgb(36, Theme.Primary), 1.4f))
            {
                g.DrawEllipse(q, 690, -150, 330, 330);
                g.DrawEllipse(q, 736, -104, 238, 238);
            }
            using (var q = new Pen(Color.FromArgb(34, Theme.Accent), 1.4f))
            {
                g.DrawEllipse(q, -120, 420, 260, 260);
                g.DrawEllipse(q, -74, 466, 168, 168);
            }

            // Qızılı və yaşıl xırda nöqtələr
            using (var firca = new SolidBrush(Color.FromArgb(210, Theme.Accent)))
            {
                g.FillEllipse(firca, 742, 146, 7, 7);
                g.FillEllipse(firca, 760, 124, 3, 3);
                g.FillEllipse(firca, 192, 482, 6, 6);
            }
            using (var firca = new SolidBrush(Color.FromArgb(150, Theme.Primary)))
            {
                g.FillEllipse(firca, 722, 170, 4, 4);
                g.FillEllipse(firca, 116, 522, 4, 4);
            }

            // Kartın altına yumşaq kölgə (bir neçə şəffaf qat)
            Rectangle kart = pnlCard.Bounds;
            for (int i = 9; i >= 1; i -= 2)
            {
                using (var yol = Theme.YuvarlaqYol(new Rectangle(kart.X - i, kart.Y - i + 5, kart.Width + i * 2, kart.Height + i * 2), 20 + i))
                using (var firca = new SolidBrush(Color.FromArgb(5 + (9 - i), 40, 32, 22)))
                {
                    g.FillPath(firca, yol);
                }
            }
        }

        // Sol brend paneli: tünd yaşıl gradient, qızılı halqalar və kiçik kitab rəfi
        private void pnlBrand_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            int w = pnlBrand.Width;
            int h = pnlBrand.Height;

            using (var bg = new LinearGradientBrush(new Rectangle(0, 0, w, h),
                Color.FromArgb(22, 86, 67), Color.FromArgb(9, 44, 34), 70f))
            {
                g.FillRectangle(bg, 0, 0, w, h);
            }

            // Yuxarı-sağda dekorativ halqalar
            using (var q = new Pen(Color.FromArgb(42, Theme.Gold), 1.2f))
            {
                g.DrawEllipse(q, 150, -80, 230, 230);
                g.DrawEllipse(q, 192, -38, 146, 146);
            }
            using (var q = new Pen(Color.FromArgb(30, Theme.SidebarText), 1f))
            {
                g.DrawEllipse(q, -90, 330, 190, 190);
            }

            // Qızılı nazik çərçivə
            using (var yol = Theme.YuvarlaqYol(new Rectangle(16, 16, w - 32, h - 32), 12))
            using (var q = new Pen(Color.FromArgb(70, Theme.Gold), 1f))
            {
                g.DrawPath(q, yol);
            }

            // Kiçik kitab rəfi (mətnin altında, dekorativ)
            int rafY = 372;
            using (var firca = new SolidBrush(Color.FromArgb(110, Theme.Gold)))
                g.FillRectangle(firca, 46, rafY, 194, 3);

            Color[] kitabRengleri =
            {
                Color.FromArgb(205, Theme.Gold),
                Color.FromArgb(70, Theme.SidebarText),
                Color.FromArgb(165, Theme.Gold),
                Color.FromArgb(105, Theme.SidebarText),
                Color.FromArgb(225, 196, 150)
            };
            int[] enler = { 20, 26, 16, 24, 18 };
            int[] hundurlukler = { 44, 54, 38, 48, 42 };
            int x = 62;
            for (int i = 0; i < enler.Length; i++)
            {
                using (var yol = Theme.YuvarlaqYol(new Rectangle(x, rafY - hundurlukler[i], enler[i], hundurlukler[i]), 3))
                using (var firca = new SolidBrush(kitabRengleri[i]))
                {
                    g.FillPath(firca, yol);
                }
                // kitabın üstündəki qızılı zolaq
                using (var firca = new SolidBrush(Color.FromArgb(120, Theme.SidebarBg)))
                    g.FillRectangle(firca, x + 3, rafY - hundurlukler[i] + 8, enler[i] - 6, 3);
                x += enler[i] + 5;
            }
            // rəfə söykənmiş kiçik kitab
            var veziyyet = g.Save();
            g.TranslateTransform(182, rafY - 12);
            g.RotateTransform(-12);
            using (var firca = new SolidBrush(Color.FromArgb(150, Theme.SidebarText)))
            using (var yol = Theme.YuvarlaqYol(new Rectangle(0, 0, 34, 11), 3))
                g.FillPath(firca, yol);
            g.Restore(veziyyet);

            // Rəfin altındakı yumşaq kölgə
            using (var firca = new SolidBrush(Color.FromArgb(40, 0, 0, 0)))
                g.FillEllipse(firca, 62, rafY + 3, 162, 8);
        }

        // Giriş sahəsinin yumru künclü fonu və haşiyəsi (fokusda zümrüd, xətada terrakota)
        private void GirisQutusu_Paint(object sender, PaintEventArgs e)
        {
            Panel p = (Panel)sender;
            bool fokus = p == pnlUser ? txtUser.Focused : txtPass.Focused;
            bool xeta = p == pnlUser ? xetaUser : xetaPass;

            Color reng = xeta ? Theme.Danger : (fokus ? Theme.Primary : Theme.InputBorder);
            float qalinliq = fokus || xeta ? 1.6f : 1.1f;

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (var yol = Theme.YuvarlaqYol(new Rectangle(0, 0, p.Width - 1, p.Height - 1), 12))
            {
                using (var fon = new SolidBrush(Theme.InputBg))
                    e.Graphics.FillPath(fon, yol);
                using (var q = new Pen(reng, qalinliq))
                    e.Graphics.DrawPath(q, yol);
            }
        }

        private void GirisQutusu_Fokus(object sender, EventArgs e)
        {
            pnlUser.Invalidate();
            pnlPass.Invalidate();
        }

        private void pnlUser_Click(object sender, EventArgs e)
        {
            txtUser.Focus();
        }

        private void pnlPass_Click(object sender, EventArgs e)
        {
            txtPass.Focus();
        }

        // ===================== GİRİŞ MƏNTİQİ =====================
        private void chkGoster_CheckedChanged(object sender, EventArgs e)
        {
            // CheckBox işarələnəndə şifrə açıq mətn kimi görünür
            txtPass.UseSystemPasswordChar = !chkGoster.Checked;
        }

        private void pnlDemo_Click(object sender, EventArgs e)
        {
            // Demo giriş məlumatlarını bir kliklə doldurur
            txtUser.Text = "admin";
            txtPass.Text = "1234";
            lblXeta.Visible = false;
            errorProvider1.Clear();
            xetaUser = false;
            xetaPass = false;
            pnlUser.Invalidate();
            pnlPass.Invalidate();
            btnLogin.Focus();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();
            lblXeta.Visible = false;
            xetaUser = false;
            xetaPass = false;
            pnlUser.Invalidate();
            pnlPass.Invalidate();

            string istifadeci = txtUser.Text.Trim();
            string sifre = txtPass.Text;
            bool dogrudur = true;

            if (istifadeci.Length == 0)
            {
                errorProvider1.SetError(pnlUser, "İstifadəçi adı boş ola bilməz.");
                xetaUser = true;
                dogrudur = false;
            }
            if (sifre.Length == 0)
            {
                errorProvider1.SetError(pnlPass, "Şifrə boş ola bilməz.");
                xetaPass = true;
                dogrudur = false;
            }
            if (!dogrudur)
            {
                pnlUser.Invalidate();
                pnlPass.Invalidate();
                SystemSounds.Hand.Play();
                return;
            }

            if (!Veriler.GirisYoxla(istifadeci, sifre))
            {
                lblXeta.Text = "İstifadəçi adı və ya şifrə yanlışdır!";
                lblXeta.Visible = true;
                errorProvider1.SetError(pnlPass, "Yanlış şifrə.");
                xetaPass = true;
                pnlPass.Invalidate();
                SystemSounds.Hand.Play();
                txtPass.SelectAll();
                txtPass.Focus();
                return;
            }

            // Uğurlu girişdən sonra yüklənmə ekranı göstərilir
            using (var splash = new SplashForm())
            {
                splash.ShowDialog();
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
