using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Media;
using System.Windows.Forms;

namespace ElektronKitabxanaSistemi
{
    /// <summary>
    /// "Kitablar" bölməsi (1180x740): solda kitab forması (qablaq önizləməsi, elektron nüsxə),
    /// sağda axtarış, janr filtri və mövcudluq süzgəci olan kataloq cədvəli.
    /// Yeni kitab əlavə etmək, seçilmişi redaktə etmək və silmək (tarixçəsi olan silinmir) mümkündür.
    /// </summary>
    public partial class KitablarForm : Form
    {
        // Redaktə vəziyyəti
        private int? redakteId = null;
        private string yeniQablaqYol = null;   // seçilmiş, hələ qovluğa köçürülməmiş qablaq faylı
        private bool qablaqSil = false;        // mövcud qablaq faylı saxlayarkən silinsin?
        private string yeniFaylYol = null;     // seçilmiş, hələ qovluğa köçürülməmiş elektron nüsxə
        private bool faylSil = false;          // mövcud elektron nüsxə saxlayarkən silinsin?
        private string aktivQablaqFayl = "";   // redaktə olunan kitabın mövcud qablaq faylının adı
        private string aktivFayl = "";         // redaktə olunan kitabın mövcud elektron faylının adı
        private bool gridYuklenir = false;
        private bool hazir = false;

        /// <summary>Pəncərə açılarkən axtarış sahəsinə yazılacaq mətn (məs. rəfdən kitab seçəndə).</summary>
        public string BaslangicAxtar { get; set; } = "";

        public KitablarForm()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
        }

        // ===================== YÜKLƏNMƏ =====================
        private void KitablarForm_Load(object sender, EventArgs e)
        {
            Theme.Cerceve(this, 18);
            Theme.KartCerceve(pnlForm, 16);
            Theme.KartCerceve(pnlList, 16);
            Theme.CiftBufer(pnlForm);
            Theme.CiftBufer(pnlList);

            // Düymələr
            Theme.Dugme(btnElave, Theme.Primary, Color.White, 10);
            Theme.YumshakDugme(btnYenile, Theme.BlueText, Theme.BlueSoft, 10);
            Theme.YumshakDugme(btnSil, Theme.RedText, Theme.RedSoft, 10);
            Theme.YumshakDugme(btnTemizle, Theme.SoftGrayText, Theme.SoftGrayBg, 10);
            foreach (var b in new[] { btnElave, btnYenile, btnSil, btnTemizle })
                b.Font = Theme.Yazi(8.75F, FontStyle.Bold);

            Theme.YumshakDugme(btnQablaqSec, Theme.PrimaryText, Theme.PrimarySoft, 8);
            Theme.YumshakDugme(btnQablaqSil, Theme.RedText, Theme.RedSoft, 8);
            Theme.YumshakDugme(btnFaylSec, Theme.AccentDark, Theme.AccentSoft, 8);
            Theme.YumshakDugme(btnFaylAc, Theme.PrimaryText, Theme.PrimarySoft, 8);
            Theme.YumshakDugme(btnFaylSil, Theme.RedText, Theme.RedSoft, 8);
            foreach (var b in new[] { btnQablaqSec, btnQablaqSil, btnFaylSec, btnFaylAc, btnFaylSil })
                b.Font = Theme.Yazi(8.25F, FontStyle.Bold);
            Theme.YumshakDugme(btnSifirla, Theme.SoftGrayText, Theme.SoftGrayBg, 8);
            btnSifirla.Font = Theme.Yazi(8.25F, FontStyle.Bold);
            Theme.Yuvarla(btnBagla, 8);
            picAxtar.Image = Theme.IkonRengi("menu_search.png", Theme.TextMuted, 14);

            // Qablaq önizləməsi yumru künclərlə
            Theme.Yuvarla(picQablaq, 8);

            // Cədvəl stili
            Theme.GridStill(dgvKitablar);
            Theme.BosCedvelMesaji(dgvKitablar, () =>
                Veriler.Kitablar.Count == 0
                    ? "Kataloq hələ boşdur. «Yeni kitab» formasından ilk kitabı əlavə edin."
                    : "Axtarışa və ya süzgəcə uyğun kitab tapılmadı.");

            // Janr siyahıları
            nudIl.Maximum = DateTime.Today.Year + 1;
            nudIl.Value = DateTime.Today.Year;
            cmbJanr.Items.Clear();
            cmbJanr.Items.AddRange(Veriler.Janrlar);
            cmbJanr.SelectedIndex = -1;

            cmbFilter.Items.Clear();
            cmbFilter.Items.Add("Bütün janrlar");
            cmbFilter.Items.AddRange(Veriler.Janrlar);
            cmbFilter.SelectedIndex = 0;

            TemizleForm();
            hazir = true;

            if (!string.IsNullOrWhiteSpace(BaslangicAxtar))
            {
                txtAxtar.Text = BaslangicAxtar.Trim();
                txtAxtar.SelectionStart = txtAxtar.TextLength;
            }
            else
            {
                GridDoldur();
            }
        }

        private void KitablarForm_KeyDown(object sender, KeyEventArgs e)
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

        // ===================== FORMANIN DOLDURULMASI / TƏMİZLƏNMƏSİ =====================
        /// <summary>Formu yeni kitab üçün sıfırlayır və cədvəldəki seçimi götürür.</summary>
        private void TemizleForm()
        {
            redakteId = null;
            yeniQablaqYol = null;
            qablaqSil = false;
            yeniFaylYol = null;
            faylSil = false;
            aktivQablaqFayl = "";
            aktivFayl = "";

            lblFormTitle.Text = "Yeni kitab";
            txtAd.Text = "";
            txtMuellif.Text = "";
            cmbJanr.SelectedIndex = -1;
            decimal il = DateTime.Today.Year;
            if (il > nudIl.Maximum) il = nudIl.Maximum;
            nudIl.Value = il;
            nudSehife.Value = 100;
            nudNusxe.Value = 1;
            txtTesvir.Text = "";
            errorProvider1.Clear();

            if (dgvKitablar.SelectedRows.Count > 0 || dgvKitablar.CurrentCell != null)
            {
                bool kohneBayraq = gridYuklenir;
                gridYuklenir = true;
                dgvKitablar.ClearSelection();
                dgvKitablar.CurrentCell = null;
                gridYuklenir = kohneBayraq;
            }

            FaylVaziyyetYenile();
            QablaqYenile();
        }

        /// <summary>Seçilmiş kitabın məlumatlarını forma yükləyir (redaktə rejimi).</summary>
        private void KitabFormaYukle(Kitab k)
        {
            redakteId = k.Id;
            yeniQablaqYol = null;
            qablaqSil = false;
            yeniFaylYol = null;
            faylSil = false;
            aktivQablaqFayl = k.Qablaq ?? "";
            aktivFayl = k.Elektron ?? "";

            lblFormTitle.Text = "Kitabı redaktə et  ·  " + k.Kod;
            txtAd.Text = k.Ad ?? "";
            txtMuellif.Text = k.Muellif ?? "";
            int janrIdx = Array.IndexOf(Veriler.Janrlar, k.Janr);
            cmbJanr.SelectedIndex = janrIdx;

            decimal il = k.Il;
            if (il < nudIl.Minimum) il = nudIl.Minimum;
            if (il > nudIl.Maximum) il = nudIl.Maximum;
            nudIl.Value = il;

            decimal seh = k.Sehife;
            if (seh < nudSehife.Minimum) seh = nudSehife.Minimum;
            if (seh > nudSehife.Maximum) seh = nudSehife.Maximum;
            nudSehife.Value = seh;

            decimal nus = k.Nusxe;
            if (nus < nudNusxe.Minimum) nus = nudNusxe.Minimum;
            if (nus > nudNusxe.Maximum) nus = nudNusxe.Maximum;
            nudNusxe.Value = nus;

            txtTesvir.Text = k.Tesvir ?? "";
            errorProvider1.Clear();
            FaylVaziyyetYenile();
            QablaqYenile();
        }

        // ===================== QABLAQ ÖNİZLƏMƏSİ =====================
        private void QablaqMelumat_Deyisdi(object sender, EventArgs e)
        {
            if (!hazir) return;
            QablaqYenile();
        }

        /// <summary>Qablaq önizləməsini yeniləyir: xüsusi şəkil → mövcud fayl → prosedur qablaq.</summary>
        private void QablaqYenile()
        {
            Image kohne = picQablaq.Image;
            picQablaq.Image = null;
            if (kohne != null) kohne.Dispose();

            string yol = "";
            if (yeniQablaqYol != null)
            {
                yol = yeniQablaqYol;
            }
            else if (!qablaqSil && !string.IsNullOrEmpty(aktivQablaqFayl))
            {
                string tam = Path.Combine(Veriler.QablaqQovluq, aktivQablaqFayl);
                if (File.Exists(tam)) yol = tam;
            }

            Image xususi = yol.Length > 0 ? Theme.SekilYukle(yol) : null;
            if (xususi != null)
            {
                picQablaq.Image = xususi;
            }
            else
            {
                string janr = cmbJanr.SelectedItem as string ?? "";
                picQablaq.Image = Theme.QablaqBitmapsi(txtAd.Text.Trim(), txtMuellif.Text.Trim(), janr,
                    picQablaq.Width, picQablaq.Height);
            }
            picQablaq.Invalidate();
        }

        private void picQablaq_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (var yol = Theme.YuvarlaqYol(new Rectangle(0, 0, picQablaq.Width - 1, picQablaq.Height - 1), 8))
            using (var q = new Pen(Theme.InputBorder, 1f))
            {
                e.Graphics.DrawPath(q, yol);
            }
        }

        private void btnQablaqSec_Click(object sender, EventArgs e)
        {
            using (var dlg = new OpenFileDialog())
            {
                dlg.Title = "Kitab üçün qablaq şəkli seçin";
                dlg.Filter = "Şəkil faylları (*.png;*.jpg;*.jpeg;*.bmp;*.gif)|*.png;*.jpg;*.jpeg;*.bmp;*.gif";
                if (dlg.ShowDialog(this) != DialogResult.OK) return;

                try
                {
                    var fi = new FileInfo(dlg.FileName);
                    if (fi.Length > 2 * 1024 * 1024)
                    {
                        Xeta("Şəkil faylının ölçüsü 2 MB-dan çox ola bilməz.");
                        return;
                    }
                    using (var test = Theme.SekilYukle(dlg.FileName))
                    {
                        if (test == null)
                        {
                            Xeta("Seçilmiş fayl şəkil kimi oxuna bilmədi.");
                            return;
                        }
                    }
                }
                catch (Exception ex)
                {
                    Xeta("Fayl yoxlanıla bilmədi:\n" + ex.Message);
                    return;
                }

                yeniQablaqYol = dlg.FileName;
                qablaqSil = false;
                QablaqYenile();
            }
        }

        private void btnQablaqSil_Click(object sender, EventArgs e)
        {
            yeniQablaqYol = null;
            qablaqSil = true;
            QablaqYenile();
        }

        // ===================== ELEKTRON NÜSXƏ =====================
        private void FaylVaziyyetYenile()
        {
            if (yeniFaylYol != null)
            {
                lblEkitabVeziyyet.Text = "Yeni: " + Path.GetFileName(yeniFaylYol);
                lblEkitabVeziyyet.ForeColor = Theme.PrimaryText;
            }
            else if (!faylSil && !string.IsNullOrEmpty(aktivFayl) && File.Exists(Path.Combine(Veriler.FaylQovluq, aktivFayl)))
            {
                lblEkitabVeziyyet.Text = "✓ " + aktivFayl;
                lblEkitabVeziyyet.ForeColor = Theme.PrimaryText;
            }
            else
            {
                lblEkitabVeziyyet.Text = "Fayl seçilməyib";
                lblEkitabVeziyyet.ForeColor = Theme.TextMuted;
            }
        }

        private void btnFaylSec_Click(object sender, EventArgs e)
        {
            using (var dlg = new OpenFileDialog())
            {
                dlg.Title = "Elektron nüsxə faylını seçin";
                dlg.Filter = "Elektron kitab faylları (*.pdf;*.epub;*.txt;*.doc;*.docx;*.fb2;*.mobi)|*.pdf;*.epub;*.txt;*.doc;*.docx;*.fb2;*.mobi|Bütün fayllar (*.*)|*.*";
                if (dlg.ShowDialog(this) != DialogResult.OK) return;

                try
                {
                    var fi = new FileInfo(dlg.FileName);
                    if (fi.Length > 25 * 1024 * 1024)
                    {
                        Xeta("Elektron nüsxənin ölçüsü 25 MB-dan çox ola bilməz.");
                        return;
                    }
                }
                catch (Exception ex)
                {
                    Xeta("Fayl yoxlanıla bilmədi:\n" + ex.Message);
                    return;
                }

                yeniFaylYol = dlg.FileName;
                faylSil = false;
                FaylVaziyyetYenile();
            }
        }

        private void btnFaylAc_Click(object sender, EventArgs e)
        {
            string yol = yeniFaylYol;
            if (yol == null && !faylSil && !string.IsNullOrEmpty(aktivFayl))
            {
                string tam = Path.Combine(Veriler.FaylQovluq, aktivFayl);
                if (File.Exists(tam)) yol = tam;
            }

            if (yol == null)
            {
                Melumat("Açmaq üçün elektron nüsxə yoxdur.\n\nƏvvəlcə «Fayl seç» düyməsi ilə elektron faylı əlavə edin və kitabı yadda saxlayın.");
                return;
            }

            try
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(yol) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                Xeta("Fayl açıla bilmədi:\n" + ex.Message);
            }
        }

        private void btnFaylSil_Click(object sender, EventArgs e)
        {
            yeniFaylYol = null;
            faylSil = true;
            FaylVaziyyetYenile();
        }

        // ===================== FAYL KÖÇÜRMƏ KÖMƏKÇİLƏRİ =====================
        /// <summary>
        /// Yeni seçilmiş qablağı Data\Qablaqlar qovluğuna köçürür və yekun fayl adını qaytarır.
        /// Köhnə qablaq dəyişdirilibsə və ya silinibsə, köhnə fayl qovluqdan silinir.
        /// </summary>
        private string QablaqFayliniHazirla(string kohneAd)
        {
            if (yeniQablaqYol != null)
            {
                Directory.CreateDirectory(Veriler.QablaqQovluq);
                string yeniAd = "qablaq_" + Guid.NewGuid().ToString("N").Substring(0, 12) +
                                Path.GetExtension(yeniQablaqYol).ToLowerInvariant();
                File.Copy(yeniQablaqYol, Path.Combine(Veriler.QablaqQovluq, yeniAd), true);
                if (!string.IsNullOrEmpty(kohneAd) && kohneAd != yeniAd)
                    KohneFayliSil(Veriler.QablaqQovluq, kohneAd);
                return yeniAd;
            }
            if (qablaqSil)
            {
                if (!string.IsNullOrEmpty(kohneAd)) KohneFayliSil(Veriler.QablaqQovluq, kohneAd);
                return "";
            }
            return kohneAd ?? "";
        }

        /// <summary>Yeni seçilmiş elektron nüsxəni Data\Fayllar qovluğuna köçürür və yekun fayl adını qaytarır.</summary>
        private string FayliHazirla(string kohneAd)
        {
            if (yeniFaylYol != null)
            {
                Directory.CreateDirectory(Veriler.FaylQovluq);
                string yeniAd = "kitab_" + Guid.NewGuid().ToString("N").Substring(0, 12) +
                                Path.GetExtension(yeniFaylYol).ToLowerInvariant();
                File.Copy(yeniFaylYol, Path.Combine(Veriler.FaylQovluq, yeniAd), true);
                if (!string.IsNullOrEmpty(kohneAd) && kohneAd != yeniAd)
                    KohneFayliSil(Veriler.FaylQovluq, kohneAd);
                return yeniAd;
            }
            if (faylSil)
            {
                if (!string.IsNullOrEmpty(kohneAd)) KohneFayliSil(Veriler.FaylQovluq, kohneAd);
                return "";
            }
            return kohneAd ?? "";
        }

        private static void KohneFayliSil(string qovluq, string ad)
        {
            if (string.IsNullOrWhiteSpace(ad)) return;
            try
            {
                string tam = Path.Combine(qovluq, ad);
                if (File.Exists(tam)) File.Delete(tam);
            }
            catch { /* fayl açıqdırsa və ya silinmirsə proqram işini davam etdirir */ }
        }

        // ===================== CƏDVƏL VƏ FİLTRLƏR =====================
        private void Filter_Deyisdi(object sender, EventArgs e)
        {
            if (!hazir) return;
            GridDoldur();
        }

        private void btnSifirla_Click(object sender, EventArgs e)
        {
            txtAxtar.Text = "";
            cmbFilter.SelectedIndex = 0;
            chkMovcud.Checked = false;
            GridDoldur();
        }

        private void GridDoldur()
        {
            gridYuklenir = true;
            dgvKitablar.Rows.Clear();

            string axtar = txtAxtar.Text.Trim();
            string janr = cmbFilter.SelectedItem as string;
            var siyahi = Veriler.Kitablar.AsEnumerable();

            if (!string.IsNullOrEmpty(janr) && janr != "Bütün janrlar")
                siyahi = siyahi.Where(k => k.Janr == janr);
            if (chkMovcud.Checked)
                siyahi = siyahi.Where(k => k.Movcud > 0);
            if (axtar.Length > 0)
            {
                siyahi = siyahi.Where(k =>
                    (k.Ad ?? "").IndexOf(axtar, StringComparison.CurrentCultureIgnoreCase) >= 0 ||
                    (k.Muellif ?? "").IndexOf(axtar, StringComparison.CurrentCultureIgnoreCase) >= 0 ||
                    (k.Kod ?? "").IndexOf(axtar, StringComparison.CurrentCultureIgnoreCase) >= 0 ||
                    (k.Janr ?? "").IndexOf(axtar, StringComparison.CurrentCultureIgnoreCase) >= 0 ||
                    k.Il.ToString().IndexOf(axtar, StringComparison.OrdinalIgnoreCase) >= 0);
            }

            var netice = siyahi.OrderBy(k => k.Id).ToList();
            foreach (var k in netice)
            {
                int idx = dgvKitablar.Rows.Add(k.Kod, k.Ad, k.Muellif, k.Janr, k.Il, k.Sehife,
                    k.Nusxe, k.Movcud, k.ElektronVarmi ? "Var" : "—");
                dgvKitablar.Rows[idx].Tag = k.Id;
                if (!string.IsNullOrWhiteSpace(k.Tesvir))
                    dgvKitablar.Rows[idx].Cells[colAd.Index].ToolTipText = k.Tesvir;
            }

            if (dgvKitablar.Rows.Count > 0)
            {
                dgvKitablar.ClearSelection();
                dgvKitablar.CurrentCell = null;
            }

            string say = "Cəmi " + netice.Count + " kitab";
            if (netice.Count != Veriler.Kitablar.Count)
                say = netice.Count + " / " + Veriler.Kitablar.Count + " kitab göstərilir";
            say += "  ·  " + netice.Sum(k => k.Nusxe) + " nüsxə, " + netice.Sum(k => k.Movcud) + " rəfdə";
            lblSay.Text = say;

            gridYuklenir = false;
        }

        private void dgvKitablar_SelectionChanged(object sender, EventArgs e)
        {
            if (gridYuklenir) return;
            if (dgvKitablar.SelectedRows.Count == 0) return;
            DataGridViewRow row = dgvKitablar.SelectedRows[0];
            if (row.Tag == null) return;

            Kitab k = Veriler.KitabTap((int)row.Tag);
            if (k != null) KitabFormaYukle(k);
        }

        private void dgvKitablar_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.Value == null) return;
            string metn = Convert.ToString(e.Value);

            if (e.ColumnIndex == colEkitab.Index)
            {
                e.CellStyle.ForeColor = metn == "Var" ? Theme.PrimaryText : Theme.TextMuted;
                e.CellStyle.SelectionForeColor = e.CellStyle.ForeColor;
            }
            else if (e.ColumnIndex == colMovcud.Index)
            {
                int movcud;
                bool say = int.TryParse(metn, out movcud);
                e.CellStyle.ForeColor = say && movcud == 0 ? Theme.Danger : Theme.PrimaryText;
                e.CellStyle.SelectionForeColor = e.CellStyle.ForeColor;
            }
        }

        // ===================== YOXLAMA =====================
        private bool FormuYoxla(out string xeta)
        {
            errorProvider1.Clear();
            xeta = "";

            string ad = txtAd.Text.Trim();
            if (ad.Length < 2)
            {
                xeta = "Kitabın adı ən azı 2 simvol olmalıdır.";
                errorProvider1.SetError(txtAd, xeta);
                txtAd.Focus();
                return false;
            }
            string muellif = txtMuellif.Text.Trim();
            if (muellif.Length < 2)
            {
                xeta = "Müəllifin adı ən azı 2 simvol olmalıdır.";
                errorProvider1.SetError(txtMuellif, xeta);
                txtMuellif.Focus();
                return false;
            }
            if (cmbJanr.SelectedIndex < 0)
            {
                xeta = "Janrı seçin.";
                errorProvider1.SetError(cmbJanr, xeta);
                cmbJanr.Focus();
                return false;
            }
            int sehife = (int)nudSehife.Value;
            if (sehife < 1 || sehife > 20000)
            {
                xeta = "Səhifə sayı 1 ilə 20000 arasında olmalıdır.";
                errorProvider1.SetError(nudSehife, xeta);
                nudSehife.Focus();
                return false;
            }
            return true;
        }

        private bool TekrarVarmi(string ad, string muellif, int? ozId)
        {
            return Veriler.Kitablar.Any(k =>
                (ozId == null || k.Id != ozId.Value) &&
                string.Equals((k.Ad ?? "").Trim(), ad, StringComparison.CurrentCultureIgnoreCase) &&
                string.Equals((k.Muellif ?? "").Trim(), muellif, StringComparison.CurrentCultureIgnoreCase));
        }

        // ===================== CRUD DÜYMƏLƏRİ =====================
        private void btnElave_Click(object sender, EventArgs e)
        {
            string xeta;
            if (!FormuYoxla(out xeta))
            {
                Xeta(xeta);
                return;
            }

            string ad = txtAd.Text.Trim();
            string muellif = txtMuellif.Text.Trim();
            if (TekrarVarmi(ad, muellif, null))
            {
                Xeta("Bu ad və müəlliflə kitab artıq kataloqdadır.\n\nMövcud kitabın nüsxə sayını artırın və ya fərqli ad yazın.");
                return;
            }

            try
            {
                Kitab k = new Kitab
                {
                    Id = Veriler.YeniKitabId(),
                    Ad = ad,
                    Muellif = muellif,
                    Janr = (string)cmbJanr.SelectedItem,
                    Il = (int)nudIl.Value,
                    Sehife = (int)nudSehife.Value,
                    Nusxe = (int)nudNusxe.Value,
                    Tesvir = txtTesvir.Text.Trim(),
                    Qablaq = QablaqFayliniHazirla(null),
                    Elektron = FayliHazirla(null)
                };

                Veriler.Kitablar.Add(k);
                Veriler.SaxlaKitablar();

                TemizleForm();
                GridDoldur();
                Melumat("«" + k.Ad + "» kataloqa əlavə edildi.\nKitabxana kodu: " + k.Kod);
            }
            catch (Exception ex)
            {
                Xeta("Kitab əlavə edilərkən xəta baş verdi:\n" + ex.Message);
            }
        }

        private void btnYenile_Click(object sender, EventArgs e)
        {
            if (redakteId == null)
            {
                Melumat("Redaktə etmək üçün əvvəlcə cədvəldən kitab seçin.");
                return;
            }

            Kitab k = Veriler.KitabTap(redakteId.Value);
            if (k == null)
            {
                TemizleForm();
                GridDoldur();
                return;
            }

            string xeta;
            if (!FormuYoxla(out xeta))
            {
                Xeta(xeta);
                return;
            }

            string ad = txtAd.Text.Trim();
            string muellif = txtMuellif.Text.Trim();
            if (TekrarVarmi(ad, muellif, k.Id))
            {
                Xeta("Bu ad və müəlliflə başqa kitab artıq kataloqdadır.");
                return;
            }

            int aktiv = Veriler.AktivVerilisSayi(k.Id);
            int yeniNusxe = (int)nudNusxe.Value;
            if (yeniNusxe < aktiv)
            {
                xeta = "Bu kitabın " + aktiv + " nüsxəsi hazırda oxuculardadır.\nNüsxə sayı ən azı " + aktiv + " olmalıdır.";
                errorProvider1.SetError(nudNusxe, xeta);
                Xeta(xeta);
                return;
            }

            try
            {
                string yeniQablaq = QablaqFayliniHazirla(k.Qablaq);
                string yeniFayl = FayliHazirla(k.Elektron);

                k.Ad = ad;
                k.Muellif = muellif;
                k.Janr = (string)cmbJanr.SelectedItem;
                k.Il = (int)nudIl.Value;
                k.Sehife = (int)nudSehife.Value;
                k.Nusxe = yeniNusxe;
                k.Tesvir = txtTesvir.Text.Trim();
                k.Qablaq = yeniQablaq;
                k.Elektron = yeniFayl;

                Veriler.SaxlaKitablar();

                TemizleForm();
                GridDoldur();
                Melumat("«" + k.Ad + "» kitabının məlumatları yeniləndi.");
            }
            catch (Exception ex)
            {
                Xeta("Kitab yenilənərkən xəta baş verdi:\n" + ex.Message);
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (redakteId == null)
            {
                Melumat("Silmək üçün əvvəlcə cədvəldən kitab seçin.");
                return;
            }

            Kitab k = Veriler.KitabTap(redakteId.Value);
            if (k == null)
            {
                TemizleForm();
                GridDoldur();
                return;
            }

            // Qadağa: veriliş tarixçəsi olan kitab silinə bilməz
            if (Veriler.KitabVerilisdəVarmi(k.Id))
            {
                SystemSounds.Hand.Play();
                MessageBox.Show(this,
                    "«" + k.Ad + "» kitabının veriliş tarixçəsi var və buna görə silinə bilməz.\n\n" +
                    "Kitabxana uçotunu qorumaq üçün tarixçəsi olan kitablar kataloqdan çıxarılmır.",
                    "Silinmir", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var cavab = MessageBox.Show(this,
                "«" + k.Ad + "» (" + k.Kod + ") kitabı kataloqdan silinsinmi?\n\nOnun qablaq və elektron nüsxə faylları da silinəcək.",
                "Silməyə təsdiq", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
            if (cavab != DialogResult.Yes) return;

            try
            {
                KohneFayliSil(Veriler.QablaqQovluq, k.Qablaq);
                KohneFayliSil(Veriler.FaylQovluq, k.Elektron);
                Veriler.Kitablar.Remove(k);
                Veriler.SaxlaKitablar();

                TemizleForm();
                GridDoldur();
            }
            catch (Exception ex)
            {
                Xeta("Kitab silinərkən xəta baş verdi:\n" + ex.Message);
            }
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            TemizleForm();
        }

        // ===================== MESAJ KÖMƏKÇİLƏRİ =====================
        private void Xeta(string metn)
        {
            SystemSounds.Hand.Play();
            MessageBox.Show(this, metn, "Yoxlama", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void Melumat(string metn)
        {
            MessageBox.Show(this, metn, "Kitablar", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
