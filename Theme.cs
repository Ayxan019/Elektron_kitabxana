using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Globalization;
using System.IO;
using System.Windows.Forms;

namespace ElektronKitabxanaSistemi
{
    /// <summary>
    /// "Emerald Shelf" teması — Apple Books / Kindle / müasir kitabxana ruhunda
    /// işıqlı, kağız çalarlı və zümrüd yaşılı dizayn:
    /// perqament fon (#F6F2E9), ağ kartlar, tünd meşə yaşılı üst zolaq (#0E3B2E),
    /// zümrüd əsas vurğu (#12805C), tunc-qızılı aksent (#C8912E),
    /// başlıqlar Palatino Linotype (serif), mətnlər Segoe UI, qəbzlər Consolas.
    /// Bütün formalar çərçivəsiz və yumru künclüdür.
    /// </summary>
    public static class Theme
    {
        // ---------- ƏSAS RƏNGLƏR ----------
        public static readonly Color Primary = Color.FromArgb(18, 128, 92);        // zümrüd yaşıl
        public static readonly Color PrimaryDark = Color.FromArgb(11, 100, 71);    // tünd zümrüd (basılmış / mətn)
        public static readonly Color PrimarySoft = Color.FromArgb(227, 243, 236);  // açıq zümrüd fon
        public static readonly Color PrimaryText = Color.FromArgb(15, 116, 84);    // açıq fonda yaşıl mətn
        public static readonly Color Accent = Color.FromArgb(200, 145, 46);        // tunc-qızılı
        public static readonly Color AccentDark = Color.FromArgb(158, 108, 20);    // tünd tunc (mətn)
        public static readonly Color AccentSoft = Color.FromArgb(251, 241, 220);   // açıq qızılı fon
        public static readonly Color Gold = Color.FromArgb(224, 176, 74);          // parlaq qızılı (tünd fonda)
        public static readonly Color GoldLight = Color.FromArgb(244, 232, 204);

        // ---------- SƏTHLƏR (FONLAR) ----------
        public static readonly Color Bg = Color.FromArgb(246, 242, 233);           // perqament fon
        public static readonly Color Surface = Color.FromArgb(255, 255, 255);      // kart səthi
        public static readonly Color SurfaceTint = Color.FromArgb(251, 249, 244);  // növbəli sətir / daxili sahə
        public static readonly Color SageSoft = Color.FromArgb(234, 241, 236);     // şalveyi-yaşıl (cədvəl başlığı)
        public static readonly Color InputBg = Color.FromArgb(252, 250, 245);      // giriş sahəsi fonu
        public static readonly Color InputBorder = Color.FromArgb(214, 206, 190);  // giriş sahəsi haşiyəsi

        // ---------- TÜND MEŞƏ YAŞILI ÜST ZOLAQ ----------
        public static readonly Color SidebarBg = Color.FromArgb(14, 59, 46);       // #0E3B2E
        public static readonly Color SidebarHover = Color.FromArgb(22, 82, 64);
        public static readonly Color SidebarActive = Color.FromArgb(30, 104, 82);
        public static readonly Color SidebarText = Color.FromArgb(233, 240, 234);
        public static readonly Color SidebarMuted = Color.FromArgb(164, 192, 180);

        // ---------- MƏTN VƏ HAŞİYƏLƏR ----------
        public static readonly Color TextDark = Color.FromArgb(24, 38, 32);        // mürəkkəb yaşılı-qara
        public static readonly Color TextSoft = Color.FromArgb(62, 82, 73);
        public static readonly Color TextMuted = Color.FromArgb(118, 134, 126);
        public static readonly Color Border = Color.FromArgb(229, 223, 210);       // nazik haşiyə
        public static readonly Color GridLine = Color.FromArgb(239, 234, 224);     // cədvəl xətləri

        // ---------- FUNKSİONAL RƏNGLƏR ----------
        public static readonly Color Danger = Color.FromArgb(194, 69, 59);         // terrakota qırmızı
        public static readonly Color DangerDark = Color.FromArgb(158, 48, 40);
        public static readonly Color DangerSoft = Color.FromArgb(251, 233, 230);
        public static readonly Color Warning = Color.FromArgb(201, 138, 27);
        public static readonly Color Success = Color.FromArgb(27, 138, 90);
        public static readonly Color SuccessDark = Color.FromArgb(17, 110, 72);
        public static readonly Color Info = Color.FromArgb(47, 111, 178);

        // ---------- YUMŞAQ (PASTEL) DÜYMƏ CÜTLƏRİ ----------
        public static readonly Color SoftGrayBg = Color.FromArgb(240, 236, 226);
        public static readonly Color SoftGrayText = Color.FromArgb(58, 74, 66);
        public static readonly Color BlueSoft = Color.FromArgb(229, 239, 250);
        public static readonly Color BlueText = Color.FromArgb(38, 92, 148);
        public static readonly Color GreenSoft = Color.FromArgb(224, 243, 234);
        public static readonly Color GreenText = Color.FromArgb(15, 116, 84);
        public static readonly Color OrangeSoft = Color.FromArgb(253, 242, 216);
        public static readonly Color OrangeText = Color.FromArgb(150, 100, 16);
        public static readonly Color RedSoft = Color.FromArgb(251, 233, 230);
        public static readonly Color RedText = Color.FromArgb(172, 52, 42);

        // ---------- ÇAP (AĞ KAĞIZ) ÜÇÜN RƏNGLƏR ----------
        public static readonly Color PrintText = Color.FromArgb(24, 38, 32);
        public static readonly Color PrintMuted = Color.FromArgb(118, 134, 126);
        public static readonly Color PrintLine = Color.FromArgb(200, 192, 175);
        public static readonly Color PrintAccent = Color.FromArgb(18, 128, 92);
        public static readonly Color PrintSoft = Color.FromArgb(240, 246, 242);

        // ---------- ŞRİFTLƏR ----------
        public const string BasliqAilesi = "Palatino Linotype";   // başlıqlar (klassik kitab serifi)
        public const string MetnAilesi = "Segoe UI";              // mətn və idarəetmə elementləri
        public const string MonoAilesi = "Consolas";              // qəbz və hesabat çapı

        /// <summary>Başlıqlar üçün Palatino Linotype şrifti qaytarır.</summary>
        public static Font Basliq(float olcu, FontStyle stil = FontStyle.Bold)
        {
            return new Font(BasliqAilesi, olcu, stil);
        }

        /// <summary>Adi mətnlər üçün Segoe UI şrifti qaytarır.</summary>
        public static Font Yazi(float olcu = 9F, FontStyle stil = FontStyle.Regular)
        {
            return new Font(MetnAilesi, olcu, stil);
        }

        /// <summary>Pul məbləğini "1 250,00 ₼" formatında qaytarır.</summary>
        public static string Pul(decimal mebleg)
        {
            return mebleg.ToString("#,##0.00", CultureInfo.InvariantCulture)
                         .Replace(",", " ").Replace(".", ",") + " ₼";
        }

        /// <summary>Tarixi "dd.MM.yyyy" formatında qaytarır.</summary>
        public static string QisaTarix(DateTime tarix)
        {
            return tarix.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture);
        }

        /// <summary>Şəkillərin yerləşdiyi qovluq (exe-nin yanındakı Images qovluğu).</summary>
        public static string ImagesQovluq
        {
            get { return Path.Combine(AppContext.BaseDirectory, "Images"); }
        }

        /// <summary>Images qovluğundan şəkil oxuyur, tapılmasa null qaytarır (proqram çökmür).</summary>
        public static Image Sekil(string ad, int olcu = 0)
        {
            try
            {
                Image xam = SekilYukle(Path.Combine(ImagesQovluq, ad));
                if (xam == null) return null;
                if (olcu <= 0) return xam;

                var bmp = new Bitmap(olcu, olcu);
                using (var g = Graphics.FromImage(bmp))
                {
                    g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    g.SmoothingMode = SmoothingMode.HighQuality;
                    g.DrawImage(xam, 0, 0, olcu, olcu);
                }
                xam.Dispose();
                return bmp;
            }
            catch
            {
                return null;
            }
        }

        /// <summary>Ağ ikonu istənilən rəngə boyayıb verilmiş ölçüdə qaytarır (şəffaflıq dəyişmir).</summary>
        public static Image IkonRengi(string ad, Color reng, int olcu)
        {
            try
            {
                Image xam = SekilYukle(Path.Combine(ImagesQovluq, ad));
                if (xam == null) return null;

                var bmp = new Bitmap(olcu, olcu);
                using (var g = Graphics.FromImage(bmp))
                using (var ia = new ImageAttributes())
                {
                    g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    g.SmoothingMode = SmoothingMode.HighQuality;

                    // Ağ piksellərin hər kanalı hədəf rəngin kanalına vurulur; şəffaflıq dəyişmir
                    var matris = new ColorMatrix(new float[][]
                    {
                        new float[] { reng.R / 255f, 0f, 0f, 0f, 0f },
                        new float[] { 0f, reng.G / 255f, 0f, 0f, 0f },
                        new float[] { 0f, 0f, reng.B / 255f, 0f, 0f },
                        new float[] { 0f, 0f, 0f, 1f, 0f },
                        new float[] { 0f, 0f, 0f, 0f, 1f }
                    });
                    ia.SetColorMatrix(matris);

                    g.DrawImage(xam, new Rectangle(0, 0, olcu, olcu), 0, 0, xam.Width, xam.Height, GraphicsUnit.Pixel, ia);
                }
                xam.Dispose();
                return bmp;
            }
            catch
            {
                return null;
            }
        }

        /// <summary>Faylı kilidləmədən şəkil oxuyur (fayl sonradan dəyişdirilə bilər).</summary>
        public static Image SekilYukle(string tamYol)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(tamYol) || !File.Exists(tamYol)) return null;
                using (var fs = new FileStream(tamYol, FileMode.Open, FileAccess.Read))
                using (var img = Image.FromStream(fs))
                {
                    return new Bitmap(img);
                }
            }
            catch
            {
                return null;
            }
        }

        /// <summary>Rəngi qədər tündləşdirir (hover effektləri üçün).</summary>
        public static Color Tundlas(Color c, double faiz)
        {
            return Color.FromArgb(
                Math.Max(0, (int)(c.R * (1 - faiz))),
                Math.Max(0, (int)(c.G * (1 - faiz))),
                Math.Max(0, (int)(c.B * (1 - faiz))));
        }

        /// <summary>Rəngi ağla qədər açır (faiz = 0 → a, faiz = 1 → ağ).</summary>
        public static Color Ac(Color c, double faiz)
        {
            return Qarisim(c, Color.White, faiz);
        }

        /// <summary>İki rəngi qarışdırır (faizB = 0 → a, faizB = 1 → b).</summary>
        public static Color Qarisim(Color a, Color b, double faizB)
        {
            return Color.FromArgb(
                (int)Math.Round(a.R + (b.R - a.R) * faizB),
                (int)Math.Round(a.G + (b.G - a.G) * faizB),
                (int)Math.Round(a.B + (b.B - a.B) * faizB));
        }

        /// <summary>Küncləri yumrulaşdırılmış düzbucaqlı yolunu qaytarır.</summary>
        public static GraphicsPath YuvarlaqYol(Rectangle r, int radius)
        {
            var yol = new GraphicsPath();
            int d = radius * 2;
            if (d > r.Width) d = r.Width;
            if (d > r.Height) d = r.Height;
            if (d <= 0)
            {
                yol.AddRectangle(r);
                return yol;
            }

            yol.AddArc(r.X, r.Y, d, d, 180, 90);
            yol.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            yol.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            yol.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            yol.CloseFigure();
            return yol;
        }

        /// <summary>Yalnız sol tərəfinin küncləri yumrulaşdırılmış düzbucaqlı yolu.</summary>
        public static GraphicsPath SolYuvarlaqYol(Rectangle r, int radius)
        {
            var yol = new GraphicsPath();
            int d = radius * 2;
            if (d > r.Width) d = r.Width;
            if (d > r.Height) d = r.Height;
            if (d <= 0)
            {
                yol.AddRectangle(r);
                return yol;
            }

            yol.AddArc(r.X, r.Y, d, d, 180, 90);
            yol.AddLine(r.Right, r.Y, r.Right, r.Bottom);
            yol.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            yol.CloseFigure();
            return yol;
        }

        /// <summary>İstənilən elementi yumrulaşdırılmış künclərlə kəsir.</summary>
        public static void Yuvarla(Control c, int radius)
        {
            if (c.Width <= 0 || c.Height <= 0) return;
            Region kohne = c.Region;
            c.Region = new Region(YuvarlaqYol(new Rectangle(0, 0, c.Width, c.Height), radius));
            if (kohne != null) kohne.Dispose();
        }

        /// <summary>Elementdə ikiqat buferləməni (titrəməsiz yenilənmə) aktivləşdirir.</summary>
        public static void CiftBufer(Control c)
        {
            var xususiyyet = typeof(Control).GetProperty("DoubleBuffered",
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
            if (xususiyyet != null) xususiyyet.SetValue(c, true, null);
        }

        /// <summary>Düyməni yumrulaşdırılmış künclü, düz (flat) əsas düyməyə çevirir.</summary>
        public static void Dugme(Button b, Color arxa, Color? yaz = null, int radius = 10)
        {
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.BackColor = arxa;
            b.ForeColor = yaz ?? Color.White;
            b.Cursor = Cursors.Hand;
            b.Font = new Font(MetnAilesi, 9.5F, FontStyle.Bold);
            b.FlatAppearance.MouseOverBackColor = Tundlas(arxa, 0.09);
            b.FlatAppearance.MouseDownBackColor = Tundlas(arxa, 0.18);
            b.UseVisualStyleBackColor = false;
            Yuvarla(b, radius);
        }

        /// <summary>Açıq fonda "soft" (yumşaq) düymə: pastel fon və uyğun tünd mətn.</summary>
        public static void YumshakDugme(Button b, Color yaz, Color arxa, int radius = 10)
        {
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.BackColor = arxa;
            b.ForeColor = yaz;
            b.Cursor = Cursors.Hand;
            b.Font = new Font(MetnAilesi, 9.5F, FontStyle.Bold);
            b.FlatAppearance.MouseOverBackColor = Qarisim(arxa, yaz, 0.12);
            b.FlatAppearance.MouseDownBackColor = Qarisim(arxa, yaz, 0.22);
            b.UseVisualStyleBackColor = false;
            Yuvarla(b, radius);
        }

        // ---------- ÇƏRÇİVƏSİZ PƏNCƏRƏLƏR ÜÇÜN KÖMƏKÇİLƏR ----------
        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern bool ReleaseCapture();
        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, int wParam, int lParam);

        /// <summary>Çərçivəsiz pəncərəni siçanla sürükləməyə başlayır (Windows API).</summary>
        public static void PencereSurukle(Form f)
        {
            ReleaseCapture();
            SendMessage(f.Handle, 0xA1, 0x2, 0);
        }

        /// <summary>Pəncərəni yumrulaşdırılmış künclərlə kəsir və ətrafına nazik haşiyə çəkir.</summary>
        public static void Cerceve(Form f, int radius)
        {
            if (f.Width <= 0 || f.Height <= 0) return;
            Region kohne = f.Region;
            f.Region = new Region(YuvarlaqYol(new Rectangle(0, 0, f.Width, f.Height), radius));
            if (kohne != null) kohne.Dispose();
            f.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var yol = YuvarlaqYol(new Rectangle(0, 0, f.Width - 1, f.Height - 1), radius))
                using (var q = new Pen(Color.FromArgb(206, 197, 178), 1.2f))
                {
                    e.Graphics.DrawPath(q, yol);
                }
            };
        }

        /// <summary>Açıq paneli yumrulaşdırılmış künclü karta çevirir (fon + nazik haşiyə).</summary>
        public static void KartCerceve(Panel p, int radius)
        {
            KartCerceve(p, radius, Border);
        }

        /// <summary>Panelə yumrulaşdırılmış künc və verilmiş rəngdə haşiyə verir.</summary>
        public static void KartCerceve(Panel p, int radius, Color kenar)
        {
            Yuvarla(p, radius);
            p.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var yol = YuvarlaqYol(new Rectangle(0, 0, p.Width - 1, p.Height - 1), radius))
                using (var q = new Pen(kenar, 1f))
                {
                    e.Graphics.DrawPath(q, yol);
                }
            };
        }

        /// <summary>
        /// Alt pəncərələrin ağ başlıq zolağı: ağ səth və alt kənarda 1px nazik haşiyə.
        /// </summary>
        public static void BasliqFon(Graphics g, int w, int h)
        {
            g.SmoothingMode = SmoothingMode.None;
            g.Clear(Surface);
            using (var q = new Pen(Border, 1f))
            {
                g.DrawLine(q, 0, h - 1, w, h - 1);
            }
        }

        /// <summary>DataGridView-ə açıq, kağız çalarlı, səliqəli "kitab rəfi" görkəmi verir.</summary>
        public static void GridStill(DataGridView g)
        {
            g.EnableHeadersVisualStyles = false;
            g.BackgroundColor = Surface;
            g.BorderStyle = BorderStyle.None;
            g.RowHeadersVisible = false;
            g.AllowUserToAddRows = false;
            g.AllowUserToDeleteRows = false;
            g.AllowUserToResizeRows = false;
            g.AllowUserToResizeColumns = false;
            g.ReadOnly = true;
            g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            g.MultiSelect = false;
            g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            g.ColumnHeadersHeight = 36;
            g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            g.RowTemplate.Height = 34;
            g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            g.GridColor = GridLine;
            g.ShowCellToolTips = true;

            // Qeyd: DataGridView-in DefaultCellStyle getter-i Designer-də təyin edildikdən sonra
            // kopya qaytara bilər, ona görə stillər birbaşa yeni obyekt kimi mənimsədilir.
            g.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = SageSoft,
                ForeColor = TextSoft,
                Font = new Font(MetnAilesi, 8F, FontStyle.Bold),
                Alignment = DataGridViewContentAlignment.MiddleLeft,
                Padding = new Padding(8, 0, 0, 0),
                SelectionBackColor = SageSoft,
                SelectionForeColor = TextSoft,
                WrapMode = DataGridViewTriState.True
            };

            g.DefaultCellStyle = new DataGridViewCellStyle
            {
                Font = new Font(MetnAilesi, 9F),
                ForeColor = TextDark,
                BackColor = Surface,
                Alignment = DataGridViewContentAlignment.MiddleLeft,
                Padding = new Padding(8, 0, 4, 0),
                SelectionBackColor = PrimarySoft,
                SelectionForeColor = TextDark
            };

            g.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = SurfaceTint,
                SelectionBackColor = PrimarySoft,
                SelectionForeColor = TextDark
            };
        }

        /// <summary>
        /// Cədvəl boş olduqda başlıq sətrinin altında mərkəzləşdirilmiş izahedici mətn göstərir.
        /// Mətn hər cizgi zamanı verilən funksiyadan oxunur (süzgəcə görə dəyişə bilər).
        /// </summary>
        public static void BosCedvelMesaji(DataGridView g, Func<string> mesaj)
        {
            g.Paint += (s, e) =>
            {
                if (g.Rows.Count > 0) return;
                string m = mesaj != null ? mesaj() : "";
                if (string.IsNullOrEmpty(m)) return;
                int ust = g.ColumnHeadersHeight;
                Rectangle r = new Rectangle(20, ust + 8, Math.Max(10, g.ClientSize.Width - 40), Math.Max(10, g.ClientSize.Height - ust - 16));
                using (var f = new Font(MetnAilesi, 9.5F, FontStyle.Italic))
                {
                    TextRenderer.DrawText(e.Graphics, m, f, r, TextMuted,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
                        TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix);
                }
            };
        }

        // ---------- KİTAB QABIĞI (prosedurla çəkilən üzlük) ----------
        /// <summary>Janr üzrə qablaq rəng cütü (yuxarı işıqlı, aşağı tünd).</summary>
        public static void JanrRengleri(string janr, out Color ust, out Color alt)
        {
            switch (janr)
            {
                case "Bədii ədəbiyyat": ust = Color.FromArgb(38, 92, 138); alt = Color.FromArgb(18, 46, 74); break;
                case "Elmi": ust = Color.FromArgb(24, 140, 102); alt = Color.FromArgb(10, 78, 58); break;
                case "Tarix": ust = Color.FromArgb(160, 96, 46); alt = Color.FromArgb(96, 54, 26); break;
                case "Fəlsəfə": ust = Color.FromArgb(92, 72, 134); alt = Color.FromArgb(48, 38, 78); break;
                case "Uşaq ədəbiyyatı": ust = Color.FromArgb(232, 132, 64); alt = Color.FromArgb(190, 74, 56); break;
                case "Dərslik": ust = Color.FromArgb(200, 148, 44); alt = Color.FromArgb(128, 92, 22); break;
                case "İnformatika": ust = Color.FromArgb(46, 64, 92); alt = Color.FromArgb(20, 30, 48); break;
                case "Poeziya": ust = Color.FromArgb(158, 66, 96); alt = Color.FromArgb(96, 36, 60); break;
                default: ust = Color.FromArgb(60, 80, 74); alt = Color.FromArgb(28, 42, 38); break;
            }
        }

        /// <summary>Janrın diaqram/etiket üçün qısa adı.</summary>
        public static string JanrQisa(string janr)
        {
            switch (janr)
            {
                case "Bədii ədəbiyyat": return "Bədii";
                case "Uşaq ədəbiyyatı": return "Uşaq";
                default: return janr ?? "";
            }
        }

        /// <summary>
        /// Kitabın adı, müəllifi və janrı əsasında proqramla qablaq (üz qabığı) çəkir:
        /// janra görə gradient fon, "onurğa" zolağı, qızılı çərçivə, serif başlıq və müəllif adı.
        /// </summary>
        public static void QablaqCiz(Graphics g, Rectangle r, string ad, string muellif, string janr, int radius = 6)
        {
            if (r.Width < 20 || r.Height < 28) return;
            ad = string.IsNullOrWhiteSpace(ad) ? "Kitab" : ad.Trim();
            muellif = string.IsNullOrWhiteSpace(muellif) ? "" : muellif.Trim();
            janr = string.IsNullOrWhiteSpace(janr) ? "Digər" : janr.Trim();

            GraphicsState veziyyet = g.Save();
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;

            float w = r.Width, h = r.Height;
            using (var yol = YuvarlaqYol(r, radius))
            {
                g.SetClip(yol, CombineMode.Intersect);

                Color ust, alt;
                JanrRengleri(janr, out ust, out alt);

                using (var bg = new LinearGradientBrush(new Rectangle(r.X, r.Y, r.Width, r.Height), ust, alt, 68f))
                    g.FillRectangle(bg, r);

                // Yuxarı-solda yumşaq işıq
                using (var yolGlow = new GraphicsPath())
                {
                    yolGlow.AddEllipse(r.X - w * 0.5f, r.Y - h * 0.4f, w * 2f, h * 1.15f);
                    using (var pgb = new PathGradientBrush(yolGlow))
                    {
                        pgb.CenterColor = Color.FromArgb(38, 255, 255, 255);
                        pgb.SurroundColors = new[] { Color.FromArgb(0, 255, 255, 255) };
                        g.FillPath(pgb, yolGlow);
                    }
                }

                // "Onurğa" zolağı (solda)
                float spine = Math.Max(5f, w / 11f);
                using (var firca = new SolidBrush(Color.FromArgb(62, 0, 0, 0)))
                    g.FillRectangle(firca, r.X, r.Y, spine, h);
                using (var qelem = new Pen(Color.FromArgb(70, 255, 255, 255), 1f))
                    g.DrawLine(qelem, r.X + spine, r.Y, r.X + spine, r.Bottom);

                float sol = r.X + spine + w * 0.07f;
                float en = r.Width - spine - w * 0.14f;
                float ustY = r.Y + h * 0.075f;

                // Qızılı haşiyə
                using (var qelem = new Pen(Color.FromArgb(165, 224, 176, 74), Math.Max(1f, w / 75f)))
                    g.DrawRectangle(qelem, sol, ustY, en, h * 0.85f);

                using (var sf = new StringFormat())
                {
                    sf.Alignment = StringAlignment.Center;
                    sf.LineAlignment = StringAlignment.Center;
                    sf.Trimming = StringTrimming.EllipsisWord;

                    // Janr (yuxarıda, qızılı, kiçik böyük hərflərlə)
                    float janrOlcu = Math.Max(5.2f, h * 0.052f);
                    using (var fJanr = new Font(MetnAilesi, janrOlcu, FontStyle.Bold))
                    using (var firca = new SolidBrush(Color.FromArgb(232, 226, 196, 132)))
                    {
                        g.DrawString(janr.ToUpperInvariant(), fJanr, firca,
                            new RectangleF(sol + 2, r.Y + h * 0.105f, en - 4, h * 0.09f), sf);
                    }

                    // Başlıq (mərkəzdə, ağ serif)
                    float basliqOlcu = Math.Max(6.6f, h * 0.098f);
                    if (basliqOlcu > 15f) basliqOlcu = 15f;
                    using (var fBasliq = new Font(BasliqAilesi, basliqOlcu, FontStyle.Bold))
                    using (var firca = new SolidBrush(Color.FromArgb(250, 248, 242)))
                    {
                        var sahe = new RectangleF(sol + 1, r.Y + h * 0.205f, en - 2, h * 0.50f);
                        g.DrawString(ad, fBasliq, firca, sahe, sf);
                    }

                    // Qızılı ayırıcı xətt
                    using (var qelem = new Pen(Color.FromArgb(190, 224, 176, 74), Math.Max(1f, w / 90f)))
                    {
                        float ortaX = r.X + spine + (r.Width - spine) / 2f;
                        float xett = Math.Max(10f, w * 0.18f);
                        g.DrawLine(qelem, ortaX - xett, r.Y + h * 0.745f, ortaX + xett, r.Y + h * 0.745f);
                    }

                    // Müəllif (aşağıda)
                    if (muellif.Length > 0)
                    {
                        float muellifOlcu = Math.Max(5.2f, h * 0.056f);
                        using (var fMuellif = new Font(MetnAilesi, muellifOlcu, FontStyle.Regular))
                        using (var firca = new SolidBrush(Color.FromArgb(230, 240, 236, 222)))
                        {
                            g.DrawString(muellif.ToUpperInvariant(), fMuellif, firca,
                                new RectangleF(sol + 2, r.Y + h * 0.775f, en - 4, h * 0.13f), sf);
                        }
                    }
                }
            }

            g.Restore(veziyyet);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (var qelem = new Pen(Color.FromArgb(36, 0, 0, 0), 1f))
            using (var yol = YuvarlaqYol(r, radius))
                g.DrawPath(qelem, yol);
        }

        /// <summary>Prosedur qablağı ayrıca bitmap kimi qaytarır (PictureBox üçün).</summary>
        public static Bitmap QablaqBitmapsi(string ad, string muellif, string janr, int w, int h)
        {
            var bmp = new Bitmap(w, h, PixelFormat.Format32bppArgb);
            using (var g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.Transparent);
                QablaqCiz(g, new Rectangle(0, 0, w, h), ad, muellif, janr, 8);
            }
            return bmp;
        }

        /// <summary>Yumru "çip" (etiket) çəkir və tutduğu eni qaytarır.</summary>
        public static int ChipCiz(Graphics g, int x, int y, string metn, Font font, Color yaz, Color arxa)
        {
            SizeF olcu = g.MeasureString(metn, font);
            int w = (int)Math.Ceiling(olcu.Width) + 18;
            int h = font.Height + 5;
            using (var yol = YuvarlaqYol(new Rectangle(x, y, w, h), h / 2))
            using (var firca = new SolidBrush(arxa))
                g.FillPath(firca, yol);
            using (var sf = new StringFormat())
            using (var firca = new SolidBrush(yaz))
            {
                sf.Alignment = StringAlignment.Center;
                sf.LineAlignment = StringAlignment.Center;
                g.DrawString(metn, font, firca, new RectangleF(x, y - 1, w, h), sf);
            }
            return w;
        }
    }
}
