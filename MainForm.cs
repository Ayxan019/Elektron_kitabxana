using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace ElektronKitabxanaSistemi
{
    /// <summary>
    /// Əsas pəncərə (1280x800) — "Emerald Shelf" idarəetmə paneli.
    /// Yuxarıda tünd meşə yaşılı üst zolaq (loqo, pill naviqasiya, istifadəçi bloku),
    /// altında başlıq sətri və canlı saat; afişa kartı (prosedur kitab qablaqları ilə),
    /// 4 göstərici kartı, "Rəfdə yenilər" kitab rəfi, "Son verilişlər",
    /// "Qaytarılmalı olanlar" və "Sürətli əmrlər" kartları.
    /// </summary>
    public partial class MainForm : Form
    {
        // "Rəfdə yenilər" kartındakı qablaq sahələri (siçanla klik üçün)
        private readonly List<Rectangle> rafSaheleri = new List<Rectangle>();
        private readonly List<int> rafKitabIdleri = new List<int>();
        private int rafHover = -1;

        public MainForm()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
        }

        // ===================== YÜKLƏNMƏ =====================
        private void MainForm_Load(object sender, EventArgs e)
        {
            picLogo.Image = Theme.Sekil("logo.png");

            // Pəncərənin sürüklənməsi (üst zolaq və afişa başlığı)
            pnlHeader.MouseDown += Pencere_MouseDown;
            picLogo.MouseDown += Pencere_MouseDown;
            lblBrand.MouseDown += Pencere_MouseDown;
            lblBrandAlt.MouseDown += Pencere_MouseDown;
            lblHeroKicker.MouseDown += Pencere_MouseDown;
            lblHeroAlt.MouseDown += Pencere_MouseDown;

            // Naviqasiya düymələri: yumru formaya salınır və ikonlar boyanır
            foreach (var b in new[] { btnNavPanel, btnNavKitablar, btnNavOxucular, btnNavVerilisler, btnNavHesabatlar, btnNavHaqqinda })
            {
                Theme.Yuvarla(b, 19);
            }
            NavAktiv(btnNavPanel, "menu_dashboard.png");

            // KPI kartları: yumru haşiyə, ikon fonu və klik
            Theme.KartCerceve(pnlKpi1, 16);
            Theme.KartCerceve(pnlKpi2, 16);
            Theme.KartCerceve(pnlKpi3, 16);
            Theme.KartCerceve(pnlKpi4, 16);
            pnlKpi1.Paint += KpiFon_Paint;
            pnlKpi2.Paint += KpiFon_Paint;
            pnlKpi3.Paint += KpiFon_Paint;
            pnlKpi4.Paint += KpiFon_Paint;
            Theme.CiftBufer(pnlKpi1);
            Theme.CiftBufer(pnlKpi2);
            Theme.CiftBufer(pnlKpi3);
            Theme.CiftBufer(pnlKpi4);

            picKpi1.Image = Theme.IkonRengi("menu_books.png", Theme.Primary, 22);
            picKpi2.Image = Theme.IkonRengi("menu_readers.png", Theme.AccentDark, 22);
            picKpi3.Image = Theme.IkonRengi("menu_loans.png", Theme.Info, 22);
            picKpi4.Image = Theme.IkonRengi("menu_clock.png", Theme.Danger, 22);

            BaglaTikla(pnlKpi1, Kpi1_Click);
            BaglaTikla(pnlKpi2, Kpi2_Click);
            BaglaTikla(pnlKpi3, Kpi3_Click);
            BaglaTikla(pnlKpi4, Kpi4_Click);

            // Rəf / verilişlər / qaytarılmalı kartları
            Theme.Yuvarla(pnlHero, 18);
            Theme.CiftBufer(pnlHero);

            Theme.KartCerceve(pnlShelf, 16);
            Theme.CiftBufer(pnlShelf);
            Theme.KartCerceve(pnlLoans, 16);
            Theme.CiftBufer(pnlLoans);
            Theme.KartCerceve(pnlDue, 16);
            Theme.CiftBufer(pnlDue);
            Theme.KartCerceve(pnlQuick, 16);

            Theme.Yuvarla(btnShelfHamisi, 9);
            Theme.Yuvarla(btnLoansHamisi, 9);

            // Hero düymələri
            Theme.Yuvarla(btnHeroKitablar, 10);
            Theme.Yuvarla(btnHeroVer, 10);
            btnHeroKitablar.FlatAppearance.MouseOverBackColor = Color.FromArgb(210, 164, 62);
            btnHeroKitablar.FlatAppearance.MouseDownBackColor = Color.FromArgb(190, 145, 48);
            btnHeroVer.FlatAppearance.MouseOverBackColor = Color.FromArgb(40, 120, 96);
            btnHeroVer.FlatAppearance.MouseDownBackColor = Color.FromArgb(46, 132, 106);

            // Sürətli əmrlər
            Theme.YumshakDugme(btnQuickVer, Theme.PrimaryText, Theme.PrimarySoft, 12);
            Theme.YumshakDugme(btnQuickOxucu, Theme.BlueText, Theme.BlueSoft, 12);
            Theme.YumshakDugme(btnQuickHesabat, Theme.AccentDark, Theme.AccentSoft, 12);
            Theme.YumshakDugme(btnQuickYedek, Theme.SoftGrayText, Theme.SoftGrayBg, 12);
            btnQuickVer.Image = Theme.IkonRengi("menu_loans.png", Theme.PrimaryText, 16);
            btnQuickOxucu.Image = Theme.IkonRengi("menu_plus.png", Theme.BlueText, 16);
            btnQuickHesabat.Image = Theme.IkonRengi("menu_reports.png", Theme.AccentDark, 16);
            btnQuickYedek.Image = Theme.IkonRengi("menu_backup.png", Theme.SoftGrayText, 16);
            Theme.YumshakDugme(btnPaneliYenile, Theme.TextMuted, Theme.Surface, 9);
            btnPaneliYenile.Font = Theme.Yazi(8.25F, FontStyle.Bold);

            Theme.Yuvarla(btnCixis, 9);
            btnCixis.Image = Theme.IkonRengi("menu_logout.png", Theme.SidebarText, 12);
            btnCixis.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnCixis.Padding = new Padding(2, 0, 0, 0);
            Theme.Yuvarla(pnlAvatar, 19);
            pnlAvatar.BackColor = Theme.SidebarBg;

            Theme.Cerceve(this, 18);

            // Saat və məlumatlar
            SaatiYenile();
            timerSaat.Start();
            RefreshDashboard();
        }

        /// <summary>Naviqasiya düymələrini aktiv/passiv görkəmə gətirir.</summary>
        private void NavAktiv(Button aktiv, string ikon)
        {
            var cedvel = new (Button Dugme, string Ikon)[]
            {
                (btnNavPanel, "menu_dashboard.png"),
                (btnNavKitablar, "menu_books.png"),
                (btnNavOxucular, "menu_readers.png"),
                (btnNavVerilisler, "menu_loans.png"),
                (btnNavHesabatlar, "menu_reports.png"),
                (btnNavHaqqinda, "menu_about.png")
            };

            foreach (var c in cedvel)
            {
                bool secili = c.Dugme == aktiv;
                c.Dugme.BackColor = secili ? Theme.SidebarActive : Theme.SidebarBg;
                c.Dugme.ForeColor = secili ? Color.White : Theme.SidebarText;
                c.Dugme.FlatAppearance.MouseOverBackColor = secili ? Theme.SidebarActive : Theme.SidebarHover;
                c.Dugme.FlatAppearance.MouseDownBackColor = Theme.SidebarActive;
                Image kohne = c.Dugme.Image;
                c.Dugme.Image = Theme.IkonRengi(c.Ikon, secili ? Color.White : Color.FromArgb(206, 224, 215), 18);
                if (kohne != null) kohne.Dispose();
            }
        }

        /// <summary>Panelə və onun bütün alt elementlərinə klik hadisəsi bağlayır.</summary>
        private static void BaglaTikla(Control kok, EventHandler hadise)
        {
            kok.Cursor = Cursors.Hand;
            kok.Click += hadise;
            foreach (Control c in kok.Controls) BaglaTikla(c, hadise);
        }

        // ===================== PƏNCƏRƏNİN SÜRÜKLƏNMƏSİ =====================
        private void Pencere_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left) Theme.PencereSurukle(this);
        }

        // ===================== ÜST ZOLAQ VƏ AVATAR =====================
        private void pnlHeader_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            int w = pnlHeader.Width;
            int h = pnlHeader.Height;

            using (var bg = new LinearGradientBrush(new Rectangle(0, 0, w + 1, h),
                Color.FromArgb(17, 70, 54), Color.FromArgb(10, 46, 36), 0f))
            {
                g.FillRectangle(bg, 0, 0, w, h);
            }

            // Dekorativ halqalar (sağ tərəfdə, çox şəffaf)
            using (var q = new Pen(Color.FromArgb(20, Theme.Gold), 1.2f))
            {
                g.DrawEllipse(q, 1010, -120, 240, 240);
                g.DrawEllipse(q, 1054, -76, 152, 152);
                g.DrawEllipse(q, 880, 36, 120, 120);
            }
            using (var firca = new SolidBrush(Color.FromArgb(38, Theme.Gold)))
            {
                g.FillEllipse(firca, 986, 22, 4, 4);
                g.FillEllipse(firca, 1034, 62, 3, 3);
                g.FillEllipse(firca, 284, 70, 3, 3);
            }

            // Alt kənarda qızılı xətt
            using (var q = new Pen(Color.FromArgb(110, Theme.Gold), 1.5f))
            {
                g.DrawLine(q, 0, h - 1.5f, w, h - 1.5f);
            }
        }

        private void pnlAvatar_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Theme.SidebarBg);

            var r = new Rectangle(1, 1, pnlAvatar.Width - 3, pnlAvatar.Height - 3);
            using (var yol = new GraphicsPath())
            {
                yol.AddEllipse(r);
                using (var bg = new LinearGradientBrush(r, Color.FromArgb(36, 122, 96), Color.FromArgb(20, 88, 68), 90f))
                    g.FillPath(bg, yol);
                using (var q = new Pen(Color.FromArgb(170, Theme.Gold), 1.4f))
                    g.DrawPath(q, yol);
            }

            using (var sf = new StringFormat())
            using (var f = Theme.Basliq(11.5F, FontStyle.Bold))
            using (var firca = new SolidBrush(Color.White))
            {
                sf.Alignment = StringAlignment.Center;
                sf.LineAlignment = StringAlignment.Center;
                g.DrawString("A", f, firca, new RectangleF(0, 0, pnlAvatar.Width, pnlAvatar.Height - 1), sf);
            }
        }

        // ===================== HERO (AFİŞA KARTI) =====================
        private void pnlHero_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;

            int w = pnlHero.Width;
            int h = pnlHero.Height;

            using (var bg = new LinearGradientBrush(new Rectangle(0, 0, w + 1, h),
                Color.FromArgb(24, 96, 73), Color.FromArgb(8, 44, 34), 12f))
            {
                g.FillRectangle(bg, 0, 0, w, h);
            }

            // Yumşaq işıq ləkəsi (sol tərəf)
            using (var yol = new GraphicsPath())
            {
                yol.AddEllipse(-160, -190, 560, 420);
                using (var pgb = new PathGradientBrush(yol))
                {
                    pgb.CenterColor = Color.FromArgb(26, 255, 255, 255);
                    pgb.SurroundColors = new[] { Color.FromArgb(0, 255, 255, 255) };
                    g.FillPath(pgb, yol);
                }
            }

            // Dekorativ halqalar (sağ tərəf)
            using (var q = new Pen(Color.FromArgb(34, Theme.Gold), 1.3f))
            {
                g.DrawEllipse(q, 800, -150, 360, 360);
                g.DrawEllipse(q, 860, -90, 240, 240);
                g.DrawEllipse(q, 912, -38, 136, 136);
            }
            using (var q = new Pen(Color.FromArgb(18, 255, 255, 255), 1f))
            {
                g.DrawEllipse(q, 640, 90, 260, 260);
            }
            using (var firca = new SolidBrush(Color.FromArgb(150, Theme.Gold)))
            {
                g.FillEllipse(firca, 936, 18, 5, 5);
                g.FillEllipse(firca, 1270, 100, 4, 4);
                g.FillEllipse(firca, 700, 34, 3, 3);
            }

            // Prosedur qablaqlar (sağ tərəfdə, bir az əyilmiş üç kitab)
            var kitaplar = Veriler.Kitablar.OrderByDescending(k => k.Id).Take(3).Reverse().ToList();
            if (kitaplar.Count > 0)
            {
                float[] merkezX = { 992f, 1080f, 1164f };
                float[] bucaq = { -10f, 2f, 11f };
                int bas = 3 - kitaplar.Count;
                const int en = 90, hundurluk = 124;

                for (int i = 0; i < kitaplar.Count; i++)
                {
                    int idx = bas + i;
                    Kitab k = kitaplar[i];

                    // Rəf xətti (kitabların altında)
                    if (i == 0)
                    {
                        using (var firca = new SolidBrush(Color.FromArgb(40, 255, 255, 255)))
                            g.FillRectangle(firca, 926, 149, 286, 2);
                    }

                    var veziyyet = g.Save();
                    g.TranslateTransform(merkezX[idx], 84f);
                    g.RotateTransform(bucaq[idx]);

                    var qablaq = new Rectangle(-en / 2, -hundurluk / 2, en, hundurluk);
                    using (var golgeYol = Theme.YuvarlaqYol(new Rectangle(qablaq.X + 5, qablaq.Y + 7, qablaq.Width, qablaq.Height), 6))
                    using (var golge = new SolidBrush(Color.FromArgb(70, 0, 0, 0)))
                    {
                        g.FillPath(golge, golgeYol);
                    }
                    Theme.QablaqCiz(g, qablaq, k.Ad, k.Muellif, k.Janr, 6);
                    g.Restore(veziyyet);
                }
            }
        }

        // ===================== KPI KARTLARI =====================
        private void KpiFon_Paint(object sender, PaintEventArgs e)
        {
            Panel p = (Panel)sender;
            Color yumshak;
            if (p == pnlKpi1) yumshak = Theme.PrimarySoft;
            else if (p == pnlKpi2) yumshak = Theme.AccentSoft;
            else if (p == pnlKpi3) yumshak = Theme.BlueSoft;
            else yumshak = Theme.DangerSoft;

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (var firca = new SolidBrush(yumshak))
                e.Graphics.FillEllipse(firca, 230, 21, 50, 50);
            using (var q = new Pen(Color.FromArgb(120, Color.White), 1f))
                e.Graphics.DrawEllipse(q, 231, 22, 48, 48);
        }

        private void Kpi1_Click(object sender, EventArgs e) { KitablariAc(); }
        private void Kpi2_Click(object sender, EventArgs e) { OxuculariAc(); }
        private void Kpi3_Click(object sender, EventArgs e) { VerilisleriAc(); }
        private void Kpi4_Click(object sender, EventArgs e) { VerilisleriAc("Gecikənlər"); }

        // ===================== RƏF KARTI ("Rəfdə yenilər") =====================
        private void pnlShelf_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;

            rafSaheleri.Clear();
            rafKitabIdleri.Clear();

            int w = pnlShelf.Width;

            // Ən çox oxunan 5 kitab
            var secilmis = Veriler.Kitablar
                .OrderByDescending(k => Veriler.KitabVerilisSayi(k.Id))
                .ThenByDescending(k => k.Id)
                .Take(5)
                .ToList();

            if (secilmis.Count == 0)
            {
                using (var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                using (var f = Theme.Yazi(9.25F))
                using (var firca = new SolidBrush(Theme.TextMuted))
                {
                    g.DrawString("Rəfdə hələ kitab yoxdur. «Kitablar» bölməsindən ilk kitabı əlavə edin.",
                        f, firca, new RectangleF(20, 60, w - 40, 90), sf);
                }
                return;
            }

            const int tileW = 132, tileH = 140, gap = 11, basX = 18, ustY = 44;
            using (var fBasliq = Theme.Yazi(8.25F, FontStyle.Bold))
            using (var fMuellif = Theme.Yazi(7.5F))
            using (var sfOrta = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center,
                Trimming = StringTrimming.EllipsisCharacter,
                FormatFlags = StringFormatFlags.NoWrap
            })
            {
                for (int i = 0; i < secilmis.Count; i++)
                {
                    Kitab k = secilmis[i];
                    var sahe = new Rectangle(basX + i * (tileW + gap), ustY, tileW, tileH);
                    rafSaheleri.Add(sahe);
                    rafKitabIdleri.Add(k.Id);

                    bool hover = i == rafHover;

                    // Kartın arxa fonu (hover zamanı açıq zümrüd)
                    if (hover)
                    {
                        using (var yol = Theme.YuvarlaqYol(sahe, 12))
                        using (var fon = new SolidBrush(Theme.PrimarySoft))
                        using (var q = new Pen(Color.FromArgb(110, Theme.Primary), 1f))
                        {
                            g.FillPath(fon, yol);
                            g.DrawPath(q, yol);
                        }
                    }

                    // Qablaq (üz qabığı)
                    int qEn = 72, qH = 96;
                    int qX = sahe.X + (tileW - qEn) / 2;
                    int qY = sahe.Y + (hover ? 5 : 9);
                    var qRect = new Rectangle(qX, qY, qEn, qH);

                    using (var golgeYol = Theme.YuvarlaqYol(new Rectangle(qX + 3, qY + 4, qEn, qH), 6))
                    using (var golge = new SolidBrush(Color.FromArgb(hover ? 46 : 26, 30, 24, 14)))
                    {
                        g.FillPath(golge, golgeYol);
                    }

                    // İstifadəçi xüsusi qablaq yükləyibsə onu, əks halda prosedur qablağı çəkirik
                    Image xususi = null;
                    string xususiYol = Veriler.QablaqFaylYolu(k);
                    if (xususiYol.Length > 0) xususi = Theme.SekilYukle(xususiYol);

                    if (xususi != null)
                    {
                        using (xususi)
                        using (var yol = Theme.YuvarlaqYol(qRect, 6))
                        {
                            g.SetClip(yol, CombineMode.Intersect);
                            g.DrawImage(xususi, qRect);
                            g.ResetClip();
                        }
                    }
                    else
                    {
                        Theme.QablaqCiz(g, qRect, k.Ad, k.Muellif, k.Janr, 6);
                    }

                    // Kitabın adı və müəllifi
                    using (var firca = new SolidBrush(hover ? Theme.PrimaryDark : Theme.TextDark))
                        g.DrawString(k.Ad, fBasliq, firca, new RectangleF(sahe.X + 7, sahe.Y + 108, tileW - 14, 16), sfOrta);
                    using (var firca = new SolidBrush(Theme.TextMuted))
                        g.DrawString(k.Muellif, fMuellif, firca, new RectangleF(sahe.X + 7, sahe.Y + 124, tileW - 14, 14), sfOrta);
                }
            }
        }

        private void pnlShelf_MouseMove(object sender, MouseEventArgs e)
        {
            int yeni = -1;
            for (int i = 0; i < rafSaheleri.Count; i++)
            {
                if (rafSaheleri[i].Contains(e.Location)) { yeni = i; break; }
            }
            if (yeni != rafHover)
            {
                rafHover = yeni;
                pnlShelf.Cursor = rafHover >= 0 ? Cursors.Hand : Cursors.Default;
                pnlShelf.Invalidate();
            }
        }

        private void pnlShelf_MouseLeave(object sender, EventArgs e)
        {
            if (rafHover != -1)
            {
                rafHover = -1;
                pnlShelf.Cursor = Cursors.Default;
                pnlShelf.Invalidate();
            }
        }

        private void pnlShelf_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;
            for (int i = 0; i < rafSaheleri.Count; i++)
            {
                if (rafSaheleri[i].Contains(e.Location) && i < rafKitabIdleri.Count)
                {
                    Kitab k = Veriler.KitabTap(rafKitabIdleri[i]);
                    if (k != null) KitablariAc(k.Ad);
                    return;
                }
            }
        }

        // ===================== SON VERİLİŞLƏR KARTI =====================
        private void pnlLoans_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;

            int w = pnlLoans.Width;
            var son = Veriler.Verilisler.OrderByDescending(v => v.VerilisTarixi).ThenByDescending(v => v.Id).Take(4).ToList();

            if (son.Count == 0)
            {
                using (var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                using (var f = Theme.Yazi(9.25F))
                using (var firca = new SolidBrush(Theme.TextMuted))
                    g.DrawString("Hələ ki heç bir kitab verilməyib.", f, firca, new RectangleF(20, 48, w - 40, 100), sf);
                return;
            }

            using (var fBasliq = Theme.Yazi(8.75F, FontStyle.Bold))
            using (var fKicik = Theme.Yazi(7.75F))
            using (var fChip = Theme.Yazi(7.25F, FontStyle.Bold))
            using (var sfSol = new StringFormat { Trimming = StringTrimming.EllipsisCharacter, FormatFlags = StringFormatFlags.NoWrap, LineAlignment = StringAlignment.Center })
            using (var sfSag = new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center, FormatFlags = StringFormatFlags.NoWrap })
            using (var qXett = new Pen(Theme.GridLine, 1f))
            {
                int y = 46;
                const int rowH = 31;
                for (int i = 0; i < son.Count; i++)
                {
                    Verilis v = son[i];

                    // Kiçik qablaq
                    MiniQablaq(g, new Rectangle(20, y + 2, 20, 26), Veriler.KitabJanr(v.KitabId));

                    // Status çipi (sağda)
                    string chipMetn;
                    Color chipYaz, chipFon;
                    if (v.Qaytarildi) { chipMetn = "Qaytarılıb"; chipYaz = Theme.GreenText; chipFon = Theme.GreenSoft; }
                    else if (v.Gecikib) { chipMetn = "Gecikib"; chipYaz = Theme.RedText; chipFon = Theme.RedSoft; }
                    else { chipMetn = "Verilib"; chipYaz = Theme.BlueText; chipFon = Theme.BlueSoft; }

                    int chipW = (int)Math.Ceiling(g.MeasureString(chipMetn, fChip).Width) + 18;
                    int chipX = w - 18 - chipW;
                    Theme.ChipCiz(g, chipX, y + 6, chipMetn, fChip, chipYaz, chipFon);

                    // Tarix (çipin solunda)
                    using (var firca = new SolidBrush(Theme.TextMuted))
                        g.DrawString(Theme.QisaTarix(v.VerilisTarixi), fKicik, firca,
                            new RectangleF(chipX - 96, y + 3, 88, 24), sfSag);

                    // Kitab adı və oxucu
                    using (var firca = new SolidBrush(Theme.TextDark))
                        g.DrawString(Veriler.KitabAd(v.KitabId), fBasliq, firca, new RectangleF(48, y + 1, chipX - 48 - 100, 16), sfSol);
                    using (var firca = new SolidBrush(Theme.TextMuted))
                        g.DrawString(v.OxucuAd + "  ·  " + Veriler.KitabKod(v.KitabId), fKicik, firca, new RectangleF(48, y + 15, chipX - 48 - 100, 15), sfSol);

                    if (i < son.Count - 1)
                        g.DrawLine(qXett, 20, y + rowH - 1, w - 20, y + rowH - 1);

                    y += rowH;
                }
            }
        }

        // ===================== QAYTARILMALI OLANLAR KARTI =====================
        private void pnlDue_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;

            int w = pnlDue.Width;
            var siyahi = Veriler.Verilisler
                .Where(v => !v.Qaytarildi)
                .OrderBy(v => v.QaytarmaTarixi)
                .Take(4)
                .ToList();

            if (siyahi.Count == 0)
            {
                using (var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                using (var f = Theme.Yazi(9.25F))
                using (var firca = new SolidBrush(Theme.TextMuted))
                    g.DrawString("Qaytarılmalı olan kitab yoxdur — hamısı rəfdədir.", f, firca, new RectangleF(20, 60, w - 40, 100), sf);
                return;
            }

            using (var fBasliq = Theme.Yazi(8.75F, FontStyle.Bold))
            using (var fKicik = Theme.Yazi(7.75F))
            using (var fChip = Theme.Yazi(7.25F, FontStyle.Bold))
            using (var sfSol = new StringFormat { Trimming = StringTrimming.EllipsisCharacter, FormatFlags = StringFormatFlags.NoWrap, LineAlignment = StringAlignment.Center })
            using (var qXett = new Pen(Theme.GridLine, 1f))
            {
                int y = 60;
                const int rowH = 31;
                for (int i = 0; i < siyahi.Count; i++)
                {
                    Verilis v = siyahi[i];

                    MiniQablaq(g, new Rectangle(20, y + 2, 20, 26), Veriler.KitabJanr(v.KitabId));

                    // Çip: gecikib / bu gün / qalıb
                    string chipMetn;
                    Color chipYaz, chipFon;
                    if (v.Gecikib) { chipMetn = "Gecikib · " + v.GecikmeGun + " gün"; chipYaz = Theme.RedText; chipFon = Theme.RedSoft; }
                    else if (v.QalanGun == 0) { chipMetn = "Bu gün son gündür"; chipYaz = Theme.OrangeText; chipFon = Theme.OrangeSoft; }
                    else { chipMetn = v.QalanGun + " gün qalıb"; chipYaz = Theme.PrimaryText; chipFon = Theme.PrimarySoft; }

                    int chipW = (int)Math.Ceiling(g.MeasureString(chipMetn, fChip).Width) + 18;
                    int chipX = w - 18 - chipW;
                    Theme.ChipCiz(g, chipX, y + 6, chipMetn, fChip, chipYaz, chipFon);

                    float metnEn = Math.Max(40, chipX - 48 - 10);
                    using (var firca = new SolidBrush(Theme.TextDark))
                        g.DrawString(Veriler.KitabAd(v.KitabId), fBasliq, firca, new RectangleF(48, y + 1, metnEn, 16), sfSol);
                    using (var firca = new SolidBrush(Theme.TextMuted))
                        g.DrawString(v.OxucuAd + "  ·  son gün: " + Theme.QisaTarix(v.QaytarmaTarixi), fKicik, firca, new RectangleF(48, y + 15, metnEn, 15), sfSol);

                    if (i < siyahi.Count - 1)
                        g.DrawLine(qXett, 20, y + rowH - 1, w - 20, y + rowH - 1);

                    y += rowH;
                }
            }
        }

        /// <summary>Kiçik ölçüdə sadələşdirilmiş kitab qablağı (cədvəl sətirləri üçün).</summary>
        private static void MiniQablaq(Graphics g, Rectangle r, string janr)
        {
            Color ust, alt;
            Theme.JanrRengleri(janr, out ust, out alt);
            GraphicsState veziyyet = g.Save();
            g.SmoothingMode = SmoothingMode.AntiAlias;

            using (var yol = Theme.YuvarlaqYol(r, 3))
            {
                g.SetClip(yol, CombineMode.Intersect);
                using (var bg = new LinearGradientBrush(new Rectangle(r.X, r.Y, r.Width + 1, r.Height + 1), ust, alt, 90f))
                    g.FillRectangle(bg, r);

                float onurga = Math.Max(3f, r.Width * 0.22f);
                using (var firca = new SolidBrush(Color.FromArgb(64, 0, 0, 0)))
                    g.FillRectangle(firca, r.X, r.Y, onurga, r.Height);

                using (var q = new Pen(Color.FromArgb(170, Theme.Gold), 1f))
                    g.DrawRectangle(q, r.X + onurga + 2, r.Y + 3, Math.Max(1, r.Width - onurga - 5), Math.Max(1, r.Height - 7));
            }

            g.Restore(veziyyet);
        }

        // ===================== DÜYMƏLƏR =====================
        private void btnNavPanel_Click(object sender, EventArgs e)
        {
            RefreshDashboard();
        }

        private void btnNavKitablar_Click(object sender, EventArgs e) { KitablariAc(); }
        private void btnNavOxucular_Click(object sender, EventArgs e) { OxuculariAc(); }
        private void btnNavVerilisler_Click(object sender, EventArgs e) { VerilisleriAc(); }

        private void btnNavHesabatlar_Click(object sender, EventArgs e)
        {
            NavAktiv(btnNavHesabatlar, "menu_reports.png");
            using (var f = new HesabatlarForm()) f.ShowDialog(this);
            NavAktiv(btnNavPanel, "menu_dashboard.png");
            RefreshDashboard();
        }

        private void btnNavHaqqinda_Click(object sender, EventArgs e)
        {
            NavAktiv(btnNavHaqqinda, "menu_about.png");
            using (var f = new HaqqindaForm()) f.ShowDialog(this);
            NavAktiv(btnNavPanel, "menu_dashboard.png");
        }

        private void btnHeroKitablar_Click(object sender, EventArgs e) { KitablariAc(); }
        private void btnHeroVer_Click(object sender, EventArgs e) { VerilisleriAc(); }

        private void btnQuickOxucu_Click(object sender, EventArgs e) { OxuculariAc(); }
        private void btnQuickHesabat_Click(object sender, EventArgs e) { btnNavHesabatlar_Click(sender, e); }

        private void btnQuickYedek_Click(object sender, EventArgs e)
        {
            using (var dlg = new FolderBrowserDialog())
            {
                dlg.Description = "Yedəyin saxlanacağı qovluğu seçin. Bütün məlumatlar, qablaqlar və elektron nüsxələr bu qovluğa köçürüləcək.";
                dlg.ShowNewFolderButton = true;
                try { dlg.SelectedPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments); } catch { }
                if (dlg.ShowDialog(this) != DialogResult.OK) return;

                try
                {
                    string netice = Veriler.YedekAl(dlg.SelectedPath);
                    MessageBox.Show(this,
                        "Yedək uğurla yaradıldı!\n\n" + netice,
                        "Yedəkləmə", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this,
                        "Yedək yaradıla bilmədi:\n" + ex.Message,
                        "Yedəkləmə xətası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnPaneliYenile_Click(object sender, EventArgs e)
        {
            RefreshDashboard();
        }

        private void btnCixis_Click(object sender, EventArgs e)
        {
            var cavab = MessageBox.Show(this,
                "Proqramdan çıxmaq istəyirsiniz?",
                "Çıxış", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
            if (cavab == DialogResult.Yes) this.Close();
        }

        // ===================== ALT FORMALARIN AÇILMASI =====================
        private void KitablariAc(string axtar = "")
        {
            NavAktiv(btnNavKitablar, "menu_books.png");
            using (var f = new KitablarForm())
            {
                f.BaslangicAxtar = axtar ?? "";
                f.ShowDialog(this);
            }
            NavAktiv(btnNavPanel, "menu_dashboard.png");
            RefreshDashboard();
        }

        private void OxuculariAc()
        {
            NavAktiv(btnNavOxucular, "menu_readers.png");
            using (var f = new OxucularForm()) f.ShowDialog(this);
            NavAktiv(btnNavPanel, "menu_dashboard.png");
            RefreshDashboard();
        }

        private void VerilisleriAc(string statusFilter = null)
        {
            NavAktiv(btnNavVerilisler, "menu_loans.png");
            using (var f = new VerilislerForm())
            {
                f.BaslangicFilter = statusFilter;
                f.ShowDialog(this);
            }
            NavAktiv(btnNavPanel, "menu_dashboard.png");
            RefreshDashboard();
        }

        // ===================== MƏLUMATLARIN YENİLƏNMƏSİ =====================
        private void timerSaat_Tick(object sender, EventArgs e)
        {
            SaatiYenile();
        }

        private void SaatiYenile()
        {
            try
            {
                var az = new CultureInfo("az-Latn-AZ");
                string metn = DateTime.Now.ToString("dd MMMM yyyy, dddd  ·  HH:mm", az);
                if (metn.Length > 0) metn = char.ToUpper(metn[0], az) + metn.Substring(1);
                lblSaat.Text = metn;
            }
            catch
            {
                lblSaat.Text = DateTime.Now.ToString("dd.MM.yyyy  ·  HH:mm");
            }
        }

        /// <summary>Panelin bütün kartlarını cari məlumatlara görə yeniləyir.</summary>
        public void RefreshDashboard()
        {
            int nov = Veriler.Kitablar.Count;
            int umumuNusxe = Veriler.Kitablar.Sum(k => k.Nusxe);
            int movcud = Veriler.Kitablar.Sum(k => k.Movcud);
            lblKpi1Value.Text = nov.ToString();
            lblKpi1Sub.Text = "Cəmi " + umumuNusxe + " nüsxə  ·  " + movcud + " rəfdə";

            int aktivOxucu = Veriler.Oxucular.Count(o => Veriler.OxucuAktivSayi(o.Id) > 0);
            lblKpi2Value.Text = Veriler.Oxucular.Count.ToString();
            lblKpi2Sub.Text = "Aktiv oxucu: " + aktivOxucu;

            var aktivler = Veriler.Verilisler.Where(v => !v.Qaytarildi).ToList();
            int bugunVerilen = Veriler.Verilisler.Count(v => v.VerilisTarixi.Date == DateTime.Today);
            lblKpi3Value.Text = aktivler.Count.ToString();
            lblKpi3Sub.Text = "Bu gün verilən: " + bugunVerilen;

            var gecikenler = aktivler.Where(v => v.Gecikib).ToList();
            lblKpi4Value.Text = gecikenler.Count.ToString();
            lblKpi4Value.ForeColor = gecikenler.Count > 0 ? Theme.Danger : Theme.TextDark;
            if (gecikenler.Count > 0)
            {
                int enUzun = gecikenler.Max(v => v.GecikmeGun);
                lblKpi4Sub.Text = "Ən uzun gecikmə: " + enUzun + " gün";
            }
            else
            {
                lblKpi4Sub.Text = "Hər şey qaydasındadır";
            }

            pnlHero.Invalidate();
            pnlShelf.Invalidate();
            pnlLoans.Invalidate();
            pnlDue.Invalidate();
        }
    }
}
