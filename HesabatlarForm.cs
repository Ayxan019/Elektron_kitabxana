using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Printing;
using System.Drawing.Text;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace ElektronKitabxanaSistemi
{
    /// <summary>
    /// Hesabatlar formu (1220x800): tarix aralığı, status və janr üzrə süzgəc,
    /// 4 statistika kartı, janrlar üzrə sütun diaqramı (GDI+ ilə Panel.Paint),
    /// ən çox verilən 5 kitab, ən aktiv 5 oxucu, süzgəcə uyğun verilişlər cədvəli,
    /// TXT faylına ixrac və çoxsəhifəli çap (PrintDocument + PrintPreviewDialog).
    /// </summary>
    public partial class HesabatlarForm : Form
    {
        // Köməkçi siniflər — diaqram və reytinqlər üçün
        private class JanrSay { public string Janr; public int Say; }
        private class KitabSay { public string Ad; public string Muellif; public int Say; }
        private class OxucuSay { public string Ad; public string Bilet; public int Say; }

        private bool hazir = false;

        private List<Verilis> siyahi = new List<Verilis>();
        private List<JanrSay> janrSaylari = new List<JanrSay>();
        private List<KitabSay> topKitablar = new List<KitabSay>();
        private List<OxucuSay> topOxucular = new List<OxucuSay>();

        // Çap üçün
        private readonly PrintDocument printDoc = new PrintDocument();
        private List<Verilis> capSiyahi = new List<Verilis>();
        private int capIndeks = 0;
        private int capSehife = 1;
        private string capBasliq = "";
        private string capYekun = "";

        public HesabatlarForm()
        {
            InitializeComponent();
            this.DoubleBuffered = true;

            printDoc.DocumentName = "Kitabxana veriliş hesabatı";
            printDoc.DefaultPageSettings.Margins = new Margins(70, 70, 60, 60);
            printDoc.BeginPrint += printDoc_BeginPrint;
            printDoc.PrintPage += printDoc_PrintPage;
        }

        // ===================== YÜKLƏNMƏ =====================
        private void HesabatlarForm_Load(object sender, EventArgs e)
        {
            Theme.Cerceve(this, 18);
            Theme.KartCerceve(pnlFilter, 16);
            Theme.KartCerceve(pnlStat1, 14);
            Theme.KartCerceve(pnlStat2, 14);
            Theme.KartCerceve(pnlStat3, 14);
            Theme.KartCerceve(pnlStat4, 14);
            Theme.KartCerceve(pnlChart, 16);
            Theme.KartCerceve(pnlTop, 16);
            Theme.KartCerceve(pnlReaders, 16);
            Theme.KartCerceve(pnlGridCard, 16);

            Theme.CiftBufer(pnlFilter);
            Theme.CiftBufer(pnlStat1);
            Theme.CiftBufer(pnlStat2);
            Theme.CiftBufer(pnlStat3);
            Theme.CiftBufer(pnlStat4);
            Theme.CiftBufer(pnlChart);
            Theme.CiftBufer(pnlTop);
            Theme.CiftBufer(pnlReaders);

            Theme.Yuvarla(btnBagla, 8);

            Theme.Dugme(btnCap, Theme.Primary, Color.White, 10);
            btnCap.Font = Theme.Yazi(8.5F, FontStyle.Bold);

            Theme.YumshakDugme(btnTxt, Theme.AccentDark, Theme.AccentSoft, 10);
            btnTxt.Font = Theme.Yazi(8.5F, FontStyle.Bold);

            Theme.YumshakDugme(btnSifirla, Theme.SoftGrayText, Theme.SoftGrayBg, 10);
            btnSifirla.Font = Theme.Yazi(8.5F, FontStyle.Bold);

            Theme.GridStill(dgvHesabat);
            dgvHesabat.RowTemplate.Height = 30;
            dgvHesabat.ColumnHeadersHeight = 32;
            Theme.BosCedvelMesaji(dgvHesabat, () => "Seçilmiş süzgəcə uyğun veriliş tapılmadı.");

            // Statistika kartlarının ikonları və rəqəm rəngləri
            picStat1.Image = Theme.IkonRengi("menu_books.png", Theme.PrimaryText, 22);
            picStat2.Image = Theme.IkonRengi("menu_return.png", Theme.PrimaryText, 22);
            picStat3.Image = Theme.IkonRengi("menu_loans.png", Theme.BlueText, 22);
            picStat4.Image = Theme.IkonRengi("menu_clock.png", Theme.Danger, 22);

            lblStat1Value.ForeColor = Theme.TextDark;
            lblStat2Value.ForeColor = Theme.PrimaryText;
            lblStat3Value.ForeColor = Theme.BlueText;
            lblStat4Value.ForeColor = Theme.Danger;

            // Süzgəclər
            cmbStatus.Items.Clear();
            cmbStatus.Items.AddRange(Veriler.StatusFilterleri);
            cmbStatus.SelectedIndex = 0;

            cmbJanr.Items.Clear();
            cmbJanr.Items.Add("Bütün janrlar");
            cmbJanr.Items.AddRange(Veriler.Janrlar);
            cmbJanr.SelectedIndex = 0;

            // Tarix aralığı: ilk açılışda bütün nümunə verilişlər görünsün deyə son 60 gün
            dtpBas.MinDate = new DateTime(2000, 1, 1);
            dtpBas.MaxDate = new DateTime(2100, 12, 31);
            dtpSon.MinDate = new DateTime(2000, 1, 1);
            dtpSon.MaxDate = new DateTime(2100, 12, 31);

            hazir = false;
            dtpBas.Value = DateTime.Today.AddDays(-60);
            dtpSon.Value = DateTime.Today;
            hazir = true;

            HesabatHazirla();
        }

        // ===================== ÇƏRÇİVƏSİZ PƏNCƏRƏ =====================
        private void HesabatlarForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape) this.Close();
        }

        private void Basliq_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left) Theme.PencereSurukle(this);
        }

        private void pnlHeader_Paint(object sender, PaintEventArgs e)
        {
            Theme.BasliqFon(e.Graphics, pnlHeader.Width, pnlHeader.Height);
        }

        private void btnBagla_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnBagla_MouseEnter(object sender, EventArgs e)
        {
            btnBagla.BackColor = Theme.DangerSoft;
            btnBagla.ForeColor = Theme.Danger;
        }

        private void btnBagla_MouseLeave(object sender, EventArgs e)
        {
            btnBagla.BackColor = Theme.Surface;
            btnBagla.ForeColor = Theme.TextMuted;
        }

        // ===================== SÜZGƏCLƏR =====================
        private void Tarix_Deyisdi(object sender, EventArgs e)
        {
            if (!hazir) return;

            // Başlanğıc tarixi son tarixdən böyükdürsə, ikisini yerində dəyişirik
            if (dtpBas.Value.Date > dtpSon.Value.Date)
            {
                hazir = false;
                if (sender == dtpBas) dtpSon.Value = dtpBas.Value;
                else dtpBas.Value = dtpSon.Value;
                hazir = true;
            }
            HesabatHazirla();
        }

        private void Filter_Deyisdi(object sender, EventArgs e)
        {
            if (!hazir) return;
            HesabatHazirla();
        }

        private void btnSifirla_Click(object sender, EventArgs e)
        {
            hazir = false;
            dtpBas.Value = DateTime.Today.AddDays(-60);
            dtpSon.Value = DateTime.Today;
            cmbStatus.SelectedIndex = 0;
            cmbJanr.SelectedIndex = 0;
            hazir = true;
            HesabatHazirla();
        }

        // ===================== HESABATIN HAZIRLANMASI =====================
        private void HesabatHazirla()
        {
            DateTime bas = dtpBas.Value.Date;
            DateTime son = dtpSon.Value.Date;
            string status = cmbStatus.SelectedItem as string ?? "Hamısı";
            string janr = cmbJanr.SelectedItem as string ?? "Bütün janrlar";

            // LINQ ilə süzgəc: tarix aralığı + status + janr
            siyahi = Veriler.Verilisler
                .Where(v => v.VerilisTarixi.Date >= bas && v.VerilisTarixi.Date <= son)
                .Where(v => status == "Hamısı" || Veriler.StatusUygundur(v, status))
                .Where(v => janr == "Bütün janrlar" || Veriler.KitabJanr(v.KitabId) == janr)
                .OrderByDescending(v => v.VerilisTarixi)
                .ThenByDescending(v => v.Id)
                .ToList();

            KartlariDoldur(bas, son);
            DiaqramHazirla();
            ReytinqHazirla();
            GridDoldur();

            pnlChart.Invalidate();
            pnlTop.Invalidate();
            pnlReaders.Invalidate();
        }

        private void KartlariDoldur(DateTime bas, DateTime son)
        {
            int cemi = siyahi.Count;
            int qaytarilan = siyahi.Count(v => v.Qaytarildi);
            int geciken = siyahi.Count(v => v.Gecikib);
            int aktiv = cemi - qaytarilan - geciken;

            lblStat1Value.Text = cemi.ToString();
            lblStat1Sub.Text = "Dövr: " + Theme.QisaTarix(bas) + " – " + Theme.QisaTarix(son);

            lblStat2Value.Text = qaytarilan.ToString();
            lblStat2Sub.Text = cemi > 0
                ? "Verilişlərin " + (100.0 * qaytarilan / cemi).ToString("0.#") + "%-i qaytarılıb"
                : "Hələ veriliş yoxdur";

            lblStat3Value.Text = aktiv.ToString();
            lblStat3Sub.Text = "Hələ qaytarılmayıb";

            lblStat4Value.Text = geciken.ToString();
            lblStat4Sub.Text = geciken > 0 ? "Diqqət tələb edir" : "Gecikən yoxdur";
            lblStat4Value.ForeColor = geciken > 0 ? Theme.Danger : Theme.PrimaryText;
        }

        /// <summary>Janrlar üzrə veriliş saylarını hesablayır (Veriler.Janrlar sırası ilə).</summary>
        private void DiaqramHazirla()
        {
            janrSaylari = new List<JanrSay>();
            foreach (string j in Veriler.Janrlar)
            {
                int say = siyahi.Count(v => Veriler.KitabJanr(v.KitabId) == j);
                if (say > 0) janrSaylari.Add(new JanrSay { Janr = j, Say = say });
            }
        }

        /// <summary>Ən çox verilən 5 kitab və ən aktiv 5 oxucunu hesablayır.</summary>
        private void ReytinqHazirla()
        {
            topKitablar = siyahi
                .GroupBy(v => v.KitabId)
                .Select(gr => new KitabSay
                {
                    Ad = Veriler.KitabAd(gr.Key),
                    Muellif = Veriler.KitabMuellif(gr.Key),
                    Say = gr.Count()
                })
                .OrderByDescending(k => k.Say)
                .ThenBy(k => k.Ad)
                .Take(5)
                .ToList();

            topOxucular = siyahi
                .GroupBy(v => v.OxucuId)
                .Select(gr => new OxucuSay
                {
                    Ad = Veriler.OxucuAd(gr.Key),
                    Bilet = Veriler.OxucuBilet(gr.Key),
                    Say = gr.Count()
                })
                .OrderByDescending(o => o.Say)
                .ThenBy(o => o.Ad)
                .Take(5)
                .ToList();
        }

        private void GridDoldur()
        {
            dgvHesabat.Rows.Clear();

            foreach (var v in siyahi)
            {
                int idx = dgvHesabat.Rows.Add(
                    v.Nomre,
                    v.OxucuAd,
                    v.KitabAd,
                    Theme.QisaTarix(v.VerilisTarixi),
                    v.StatusMetni);

                dgvHesabat.Rows[idx].Tag = v.Id;

                string ipucu = "Qəbz №: " + v.Nomre +
                               "\nOxucu: " + v.OxucuAd + " (" + Veriler.OxucuBilet(v.OxucuId) + ")" +
                               "\nKitab: " + v.KitabAd + " — " + Veriler.KitabMuellif(v.KitabId) +
                               "\nVerilib: " + v.VerilisTarixi.ToString("dd.MM.yyyy HH:mm") +
                               "\nQaytarma: " + v.QaytarmaTarixi.ToString("dd.MM.yyyy") + " (saat 18:00-dək)";
                if (v.Qaytarildi && v.Faktiki.HasValue)
                    ipucu += "\nQaytarılıb: " + v.Faktiki.Value.ToString("dd.MM.yyyy HH:mm") +
                             (v.GecikmeGun > 0 ? " (" + v.GecikmeGun + " gün gecikmə ilə)" : "");
                dgvHesabat.Rows[idx].Cells[colHKitab.Index].ToolTipText = ipucu;
                dgvHesabat.Rows[idx].Cells[colHStatus.Index].ToolTipText = ipucu;
            }

            if (dgvHesabat.Rows.Count > 0)
            {
                dgvHesabat.ClearSelection();
                dgvHesabat.CurrentCell = null;
            }

            lblGridAlt.Text = "Süzgəcə uyğun " + siyahi.Count + " veriliş" +
                              (siyahi.Count != Veriler.Verilisler.Count ? "  (cəmi " + Veriler.Verilisler.Count + ")" : "");
        }

        private void dgvHesabat_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.Value == null) return;
            if (e.ColumnIndex != colHStatus.Index) return;

            string metn = Convert.ToString(e.Value);
            Color reng;
            if (metn.StartsWith("Qaytarılıb")) reng = Theme.PrimaryText;
            else if (metn.StartsWith("Gecikib")) reng = Theme.Danger;
            else reng = Theme.BlueText;

            e.CellStyle.ForeColor = reng;
            e.CellStyle.SelectionForeColor = reng;
        }

        // ===================== STATİSTİKA KARTLARININ FONU =====================
        private void StatFon_Paint(object sender, PaintEventArgs e)
        {
            var p = sender as Panel;
            if (p == null) return;

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            // Sağ üst küncdə çox yumşaq rəngli dairə (dekorativ)
            using (var firca = new SolidBrush(Color.FromArgb(120, Theme.SageSoft)))
                e.Graphics.FillEllipse(firca, p.Width - 66, -26, 96, 96);
            using (var firca = new SolidBrush(Color.FromArgb(200, Theme.Surface)))
                e.Graphics.FillEllipse(firca, p.Width - 44, 8, 44, 44);

            // Sol kənarda 4px rəngli lent
            Color lent = Theme.Primary;
            if (p == pnlStat2) lent = Theme.Primary;
            else if (p == pnlStat3) lent = Theme.Info;
            else if (p == pnlStat4) lent = Theme.Danger;

            using (var yol = Theme.YuvarlaqYol(new Rectangle(0, 0, 8, p.Height), 6))
            using (var firca = new SolidBrush(lent))
                e.Graphics.FillPath(firca, yol);
        }

        // ===================== JANR DİAQRAHI (GDI+) =====================
        private void pnlChart_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            int w = pnlChart.Width;
            int h = pnlChart.Height;

            using (var fBos = new Font(Theme.MetnAilesi, 10F, FontStyle.Italic))
            using (var fircaBos = new SolidBrush(Theme.TextMuted))
            using (var mfBos = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            using (var fOx = new Font(Theme.MetnAilesi, 7.75F))
            using (var fircaOx = new SolidBrush(Theme.TextMuted))
            using (var fDeyer = new Font(Theme.MetnAilesi, 8F, FontStyle.Bold))
            using (var fircaDeyer = new SolidBrush(Theme.TextDark))
            using (var fAd = new Font(Theme.MetnAilesi, 8F))
            using (var fircaAd = new SolidBrush(Theme.TextSoft))
            using (var xett = new Pen(Theme.GridLine, 1f))
            using (var ox = new Pen(Theme.Border, 1.25f))
            {
                if (janrSaylari.Count == 0)
                {
                    g.DrawString("Seçilmiş süzgəcə uyğun veriliş yoxdur.", fBos, fircaBos,
                        new RectangleF(18, 56, w - 36, h - 70), mfBos);
                    return;
                }

                int sol = 44, sag = 16, ust = 64, alt = 36;
                int plotW = w - sol - sag;
                int plotH = h - ust - alt;

                int max = janrSaylari.Max(j => j.Say);
                int addim = (int)Math.Ceiling(max / 4.0);
                if (addim < 1) addim = 1;
                int maxY = addim * 4;

                // Köməkçi üfüqi xətlər və şkala rəqəmləri
                for (int i = 0; i <= 4; i++)
                {
                    float y = ust + plotH - plotH * i / 4f;
                    g.DrawLine(xett, sol, y, sol + plotW, y);
                    string etiket = (addim * i).ToString();
                    g.DrawString(etiket, fOx, fircaOx, new RectangleF(4, y - 8, sol - 10, 16),
                        new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center });
                }

                g.DrawLine(ox, sol, ust, sol, ust + plotH);
                g.DrawLine(ox, sol, ust + plotH, sol + plotW, ust + plotH);

                int n = janrSaylari.Count;
                float slot = plotW / (float)n;
                float sutunEn = Math.Min(46f, slot * 0.52f);

                for (int i = 0; i < n; i++)
                {
                    JanrSay js = janrSaylari[i];
                    float sutunH = js.Say / (float)maxY * (plotH - 8);
                    if (sutunH < 4f) sutunH = 4f;

                    float x = sol + slot * i + (slot - sutunEn) / 2f;
                    float y = ust + plotH - sutunH;

                    Color ustReng, altReng;
                    Theme.JanrRengleri(js.Janr, out ustReng, out altReng);

                    var barRect = new Rectangle((int)Math.Round(x), (int)Math.Round(y), (int)Math.Round(sutunEn), (int)Math.Round(sutunH) + 2);
                    using (var lg = new LinearGradientBrush(new Rectangle(barRect.X, barRect.Y - 1, barRect.Width, barRect.Height + 2), ustReng, altReng, 90f))
                    using (var yol = Theme.YuvarlaqYol(barRect, Math.Min(6, barRect.Width / 3)))
                    {
                        g.FillPath(lg, yol);
                    }

                    // Sütunun üstündə dəyər
                    g.DrawString(js.Say.ToString(), fDeyer, fircaDeyer,
                        new RectangleF(x - 10, y - 20, sutunEn + 20, 16),
                        new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center });

                    // Altında janrın qısa adı
                    g.DrawString(Theme.JanrQisa(js.Janr), fAd, fircaAd,
                        new RectangleF(sol + slot * i, ust + plotH + 8, slot, 18),
                        new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center });
                }
            }
        }

        // ===================== TOP KİTABLAR (GDI+) =====================
        private void pnlTop_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            int w = pnlTop.Width;
            int h = pnlTop.Height;

            using (var fBos = new Font(Theme.MetnAilesi, 10F, FontStyle.Italic))
            using (var fircaBos = new SolidBrush(Theme.TextMuted))
            using (var mfBos = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            using (var fSira = new Font(Theme.MetnAilesi, 9F, FontStyle.Bold))
            using (var fBas = new Font(Theme.MetnAilesi, 8.75F, FontStyle.Bold))
            using (var fircaBas = new SolidBrush(Theme.TextDark))
            using (var fSay = new Font(Theme.MetnAilesi, 8.5F, FontStyle.Bold))
            using (var fircaSay = new SolidBrush(Theme.TextSoft))
            using (var mfSol = new StringFormat { Alignment = StringAlignment.Near, LineAlignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisCharacter, FormatFlags = StringFormatFlags.NoWrap })
            using (var mfSag = new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center })
            using (var mfOrta = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            {
                if (topKitablar.Count == 0)
                {
                    g.DrawString("Bu dövr üçün veriliş məlumatı yoxdur.", fBos, fircaBos,
                        new RectangleF(18, 52, w - 36, h - 66), mfBos);
                    return;
                }

                int basY = 64, setirH = 36;
                int maxSay = topKitablar.Max(k => k.Say);
                float barMaks = 330f;

                for (int i = 0; i < topKitablar.Count; i++)
                {
                    KitabSay k = topKitablar[i];
                    int y = basY + i * setirH;
                    bool birinci = i == 0;

                    // Sıra nişanı (dairə)
                    var nisan = new Rectangle(20, y + 3, 24, 24);
                    using (var firca = new SolidBrush(birinci ? Theme.AccentSoft : Theme.PrimarySoft))
                        g.FillEllipse(firca, nisan);
                    using (var firca = new SolidBrush(birinci ? Theme.AccentDark : Theme.PrimaryText))
                        g.DrawString((i + 1).ToString(), fSira, firca, new RectangleF(nisan.X, nisan.Y - 1, nisan.Width, nisan.Height), mfOrta);

                    // Kitabın adı
                    g.DrawString(k.Ad, fBas, fircaBas, new RectangleF(54, y - 1, w - 136, 20), mfSol);

                    // Say göstəricisi
                    g.DrawString(k.Say + " dəfə", fSay, fircaSay, new RectangleF(w - 112, y - 1, 92, 20), mfSag);

                    // Zolaq (bar)
                    float barW = Math.Max(10f, k.Say / (float)maxSay * barMaks);
                    var bar = new Rectangle(54, y + 20, (int)barW, 5);
                    using (var yol = Theme.YuvarlaqYol(bar, 3))
                    using (var firca = new SolidBrush(birinci ? Theme.Accent : Theme.Primary))
                        g.FillPath(firca, yol);
                }
            }
        }

        // ===================== TOP OXUCULAR (GDI+) =====================
        private void pnlReaders_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            int w = pnlReaders.Width;
            int h = pnlReaders.Height;

            using (var fBos = new Font(Theme.MetnAilesi, 10F, FontStyle.Italic))
            using (var fircaBos = new SolidBrush(Theme.TextMuted))
            using (var mfBos = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            using (var fSira = new Font(Theme.MetnAilesi, 8.25F, FontStyle.Bold))
            using (var fBas = new Font(Theme.MetnAilesi, 8.75F, FontStyle.Bold))
            using (var fircaBas = new SolidBrush(Theme.TextDark))
            using (var fSay = new Font(Theme.MetnAilesi, 8.25F, FontStyle.Bold))
            using (var fircaSay = new SolidBrush(Theme.TextSoft))
            using (var mfSol = new StringFormat { Alignment = StringAlignment.Near, LineAlignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisCharacter, FormatFlags = StringFormatFlags.NoWrap })
            using (var mfSag = new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center })
            using (var mfOrta = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            {
                if (topOxucular.Count == 0)
                {
                    g.DrawString("Bu dövr üçün oxucu məlumatı yoxdur.", fBos, fircaBos,
                        new RectangleF(18, 52, w - 36, h - 66), mfBos);
                    return;
                }

                int basY = 64, setirH = 32;
                int maxSay = topOxucular.Max(o => o.Say);
                float barMaks = 320f;

                for (int i = 0; i < topOxucular.Count; i++)
                {
                    OxucuSay o = topOxucular[i];
                    int y = basY + i * setirH;
                    bool birinci = i == 0;

                    var nisan = new Rectangle(20, y + 1, 22, 22);
                    using (var firca = new SolidBrush(birinci ? Theme.AccentSoft : Theme.BlueSoft))
                        g.FillEllipse(firca, nisan);
                    using (var firca = new SolidBrush(birinci ? Theme.AccentDark : Theme.BlueText))
                        g.DrawString((i + 1).ToString(), fSira, firca, new RectangleF(nisan.X, nisan.Y - 1, nisan.Width, nisan.Height), mfOrta);

                    g.DrawString(o.Ad + "  ·  " + o.Bilet, fBas, fircaBas, new RectangleF(50, y - 3, w - 156, 18), mfSol);
                    g.DrawString(o.Say + " veriliş", fSay, fircaSay, new RectangleF(w - 110, y - 3, 92, 18), mfSag);

                    float barW = Math.Max(10f, o.Say / (float)maxSay * barMaks);
                    var bar = new Rectangle(50, y + 17, (int)barW, 4);
                    using (var yol = Theme.YuvarlaqYol(bar, 2))
                    using (var firca = new SolidBrush(birinci ? Theme.Accent : Theme.Info))
                        g.FillPath(firca, yol);
                }
            }
        }

        // ===================== TXT FAYLINA İXRAC =====================
        private static string Kes(string s, int uzunluq)
        {
            if (string.IsNullOrEmpty(s)) return "";
            return s.Length <= uzunluq ? s : s.Substring(0, uzunluq - 1) + "…";
        }

        private void btnTxt_Click(object sender, EventArgs e)
        {
            if (siyahi.Count == 0)
            {
                MessageBox.Show(this, "Hesabatda məlumat yoxdur. Əvvəlcə süzgəci dəyişin.",
                    "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string status = cmbStatus.SelectedItem as string ?? "Hamısı";
            string janr = cmbJanr.SelectedItem as string ?? "Bütün janrlar";

            using (var sfd = new SaveFileDialog())
            {
                sfd.Title = "Kitabxana hesabatını TXT faylı kimi saxla";
                sfd.Filter = "Mətn faylı (*.txt)|*.txt";
                sfd.FileName = "KitabxanaHesabati_" + DateTime.Now.ToString("yyyyMMdd_HHmm") + ".txt";
                sfd.OverwritePrompt = true;
                try { sfd.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments); } catch { }

                if (sfd.ShowDialog(this) != DialogResult.OK) return;

                try
                {
                    int cemi = siyahi.Count;
                    int qaytarilan = siyahi.Count(v => v.Qaytarildi);
                    int geciken = siyahi.Count(v => v.Gecikib);
                    int aktiv = cemi - qaytarilan - geciken;

                    var sb = new StringBuilder();
                    sb.AppendLine("ELEKTRON KİTABXANA SİSTEMİ");
                    sb.AppendLine("VERİLİŞLƏR HESABATI");
                    sb.AppendLine(new string('=', 74));
                    sb.AppendLine("Dövr            : " + Theme.QisaTarix(dtpBas.Value) + " – " + Theme.QisaTarix(dtpSon.Value));
                    sb.AppendLine("Status süzgəci  : " + status);
                    sb.AppendLine("Janr süzgəci    : " + janr);
                    sb.AppendLine("Hazırlanma vaxtı: " + DateTime.Now.ToString("dd.MM.yyyy HH:mm"));
                    sb.AppendLine(new string('-', 74));
                    sb.AppendLine("Veriliş sayı    : " + cemi);
                    sb.AppendLine("Qaytarılan      : " + qaytarilan);
                    sb.AppendLine("Aktiv           : " + aktiv);
                    sb.AppendLine("Gecikən         : " + geciken);
                    sb.AppendLine(new string('=', 74));
                    sb.AppendLine();
                    sb.AppendLine("Qəbz №\tOxucu\tKitab\tVerilib\tQaytarma\tStatus");

                    foreach (var v in siyahi)
                    {
                        sb.AppendLine(
                            v.Nomre + "\t" +
                            v.OxucuAd + "\t" +
                            v.KitabAd + "\t" +
                            Theme.QisaTarix(v.VerilisTarixi) + "\t" +
                            Theme.QisaTarix(v.QaytarmaTarixi) + "\t" +
                            v.StatusMetni);
                    }

                    sb.AppendLine();
                    sb.AppendLine("— Elektron Kitabxana Sistemi tərəfindən avtomatik yaradılmışdır");

                    File.WriteAllText(sfd.FileName, sb.ToString(), new UTF8Encoding(false));
                    MessageBox.Show(this, "Hesabat TXT faylına yazıldı:\n\n" + sfd.FileName,
                        "Hesabat saxlanıldı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, "Fayl yazıla bilmədi:\n" + ex.Message,
                        "Saxlama xətası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // ===================== ÇAP =====================
        private void btnCap_Click(object sender, EventArgs e)
        {
            if (siyahi.Count == 0)
            {
                MessageBox.Show(this, "Çap üçün hesabatda məlumat yoxdur.", "Xəbərdarlıq",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string status = cmbStatus.SelectedItem as string ?? "Hamısı";
            string janr = cmbJanr.SelectedItem as string ?? "Bütün janrlar";

            int cemi = siyahi.Count;
            int qaytarilan = siyahi.Count(v => v.Qaytarildi);
            int geciken = siyahi.Count(v => v.Gecikib);
            int aktiv = cemi - qaytarilan - geciken;

            capSiyahi = siyahi;
            capIndeks = 0;
            capSehife = 1;
            capBasliq = "Dövr: " + Theme.QisaTarix(dtpBas.Value) + " – " + Theme.QisaTarix(dtpSon.Value) +
                        "   |   Status: " + status + "   |   Janr: " + janr;
            capYekun = "Veriliş sayı: " + cemi + "      Qaytarılan: " + qaytarilan +
                       "      Aktiv: " + aktiv + "      Gecikən: " + geciken;

            try
            {
                using (var ppd = new PrintPreviewDialog())
                {
                    ppd.Document = printDoc;
                    ppd.Text = "Hesabat — çap önizləməsi";
                    ppd.Width = 960;
                    ppd.Height = 740;
                    ppd.StartPosition = FormStartPosition.CenterParent;
                    ppd.UseAntiAlias = true;
                    ppd.ShowIcon = false;
                    ppd.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(this,
                    "Çap önizləməsi açıla bilmədi.\n\n" + ex.Message +
                    "\n\nQeyd: kompüterdə printer quraşdırılmayıbsa çap mümkün olmaya bilər. Hesabatı TXT kimi saxlaya bilərsiniz.",
                    "Çap xətası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void printDoc_BeginPrint(object sender, PrintEventArgs e)
        {
            capIndeks = 0;
            capSehife = 1;
        }

        private void printDoc_PrintPage(object sender, PrintPageEventArgs e)
        {
            e.Graphics.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

            int sol = e.MarginBounds.Left;
            int ust = e.MarginBounds.Top;
            int en = e.MarginBounds.Width;
            int y = ust;

            using (var fBasliq = new Font(Theme.BasliqAilesi, 17F, FontStyle.Bold))
            using (var fAlt = new Font(Theme.MetnAilesi, 8.5F))
            using (var fBas = new Font(Theme.MetnAilesi, 8F, FontStyle.Bold))
            using (var fSetir = new Font(Theme.MetnAilesi, 8.25F))
            using (var qelem = new Pen(Theme.PrintAccent, 2f))
            using (var xett = new Pen(Theme.PrintLine, 1f))
            using (var firca = new SolidBrush(Theme.PrintText))
            using (var solgun = new SolidBrush(Theme.PrintMuted))
            using (var yasil = new SolidBrush(Theme.PrintAccent))
            using (var basFirca = new SolidBrush(Theme.PrintSoft))
            using (var qirmizi = new SolidBrush(Theme.Danger))
            using (var mavi = new SolidBrush(Theme.BlueText))
            using (var mfSol = new StringFormat { Alignment = StringAlignment.Near, LineAlignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisCharacter, FormatFlags = StringFormatFlags.NoWrap })
            using (var mfSag = new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center })
            {
                if (capSehife == 1)
                {
                    e.Graphics.DrawString("Elektron Kitabxana", fBasliq, firca, sol, y);
                    e.Graphics.DrawString("Verilişlər hesabatı", fAlt, solgun, sol + 2, y + 30);
                    y += 52;
                    e.Graphics.DrawString(capBasliq, fAlt, solgun, sol, y);
                    y += 18;
                    e.Graphics.DrawString(capYekun, fBas, firca, sol, y);
                    y += 22;
                    e.Graphics.DrawLine(qelem, sol, y, sol + en, y);
                    y += 12;
                }
                else
                {
                    e.Graphics.DrawString("Elektron Kitabxana  ·  Verilişlər hesabatı (davamı)", fBas, solgun, sol, y);
                    y += 20;
                }

                // Cədvəl başlığı
                var basRect = new Rectangle(sol, y, en, 24);
                e.Graphics.FillRectangle(basFirca, basRect);
                e.Graphics.DrawString("Qəbz №", fBas, yasil, new RectangleF(sol + en * 0.01f, y, en * 0.15f, 24), mfSol);
                e.Graphics.DrawString("Oxucu", fBas, yasil, new RectangleF(sol + en * 0.16f, y, en * 0.21f, 24), mfSol);
                e.Graphics.DrawString("Kitab", fBas, yasil, new RectangleF(sol + en * 0.37f, y, en * 0.27f, 24), mfSol);
                e.Graphics.DrawString("Verilib", fBas, yasil, new RectangleF(sol + en * 0.64f, y, en * 0.10f, 24), mfSol);
                e.Graphics.DrawString("Qaytarma", fBas, yasil, new RectangleF(sol + en * 0.74f, y, en * 0.11f, 24), mfSol);
                e.Graphics.DrawString("Status", fBas, yasil, new RectangleF(sol + en * 0.85f, y, en * 0.14f, 24), mfSol);
                y += 26;

                int setirH = 21;
                bool ilkSetir = true;

                while (capIndeks < capSiyahi.Count)
                {
                    if (y + setirH > e.MarginBounds.Bottom - 36)
                    {
                        e.HasMorePages = true;
                        return;
                    }

                    Verilis v = capSiyahi[capIndeks];

                    if (!ilkSetir)
                        e.Graphics.DrawLine(xett, sol, y, sol + en, y);
                    ilkSetir = false;

                    e.Graphics.DrawString(v.Nomre, fSetir, firca,
                        new RectangleF(sol + en * 0.01f, y, en * 0.15f, setirH), mfSol);
                    e.Graphics.DrawString(v.OxucuAd, fSetir, firca,
                        new RectangleF(sol + en * 0.16f, y, en * 0.21f, setirH), mfSol);
                    e.Graphics.DrawString(v.KitabAd, fSetir, firca,
                        new RectangleF(sol + en * 0.37f, y, en * 0.27f, setirH), mfSol);
                    e.Graphics.DrawString(Theme.QisaTarix(v.VerilisTarixi), fSetir, firca,
                        new RectangleF(sol + en * 0.64f, y, en * 0.10f, setirH), mfSol);
                    e.Graphics.DrawString(Theme.QisaTarix(v.QaytarmaTarixi), fSetir, firca,
                        new RectangleF(sol + en * 0.74f, y, en * 0.11f, setirH), mfSol);

                    Brush statusFirca = firca;
                    if (v.Qaytarildi) statusFirca = yasil;
                    else if (v.Gecikib) statusFirca = qirmizi;
                    else statusFirca = mavi;

                    e.Graphics.DrawString(Veriler.Kisalt(v.StatusMetni, 22), fBas, statusFirca,
                        new RectangleF(sol + en * 0.85f, y, en * 0.145f, setirH), mfSol);

                    y += setirH;
                    capIndeks++;
                }

                // Alt yazı
                float altY = e.MarginBounds.Bottom - 28;
                e.Graphics.DrawLine(xett, sol, altY, sol + en, altY);
                e.Graphics.DrawString("Elektron Kitabxana Sistemi  ·  " + DateTime.Now.ToString("dd.MM.yyyy HH:mm"),
                    fAlt, solgun, sol, altY + 5);
                e.Graphics.DrawString("Səhifə " + capSehife, fAlt, solgun,
                    new RectangleF(sol, altY + 5, en, 18), mfSag);

                capSehife++;
                e.HasMorePages = false;
            }
        }
    }
}
