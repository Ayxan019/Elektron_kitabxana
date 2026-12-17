using System;
using System.Drawing;
using System.Linq;
using System.Media;
using System.Windows.Forms;

namespace ElektronKitabxanaSistemi
{
    /// <summary>
    /// "Oxucular" bölməsi (1080x700): solda oxucu kartı forması (ad, telefon, e-poçt, ünvan,
    /// qeydiyyat tarixi, qeyd), sağda axtarış və oxucu cədvəli (bilet, aktiv kitab sayı, cəmi veriliş).
    /// Veriliş tarixçəsi olan oxucu silinə bilməz.
    /// </summary>
    public partial class OxucularForm : Form
    {
        private int? redakteId = null;
        private bool gridYuklenir = false;
        private bool hazir = false;

        public OxucularForm()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
        }

        // ===================== YÜKLƏNMƏ =====================
        private void OxucularForm_Load(object sender, EventArgs e)
        {
            Theme.Cerceve(this, 18);
            Theme.KartCerceve(pnlForm, 16);
            Theme.KartCerceve(pnlList, 16);
            Theme.CiftBufer(pnlForm);
            Theme.CiftBufer(pnlList);
            Theme.Yuvarla(pnlInfo, 10);
            Theme.Yuvarla(btnBagla, 8);

            Theme.Dugme(btnElave, Theme.Primary, Color.White, 10);
            Theme.YumshakDugme(btnYenile, Theme.BlueText, Theme.BlueSoft, 10);
            Theme.YumshakDugme(btnSil, Theme.RedText, Theme.RedSoft, 10);
            Theme.YumshakDugme(btnTemizle, Theme.SoftGrayText, Theme.SoftGrayBg, 10);
            foreach (var b in new[] { btnElave, btnYenile, btnSil, btnTemizle })
                b.Font = Theme.Yazi(8.5F, FontStyle.Bold);

            Theme.YumshakDugme(btnSifirla, Theme.SoftGrayText, Theme.SoftGrayBg, 8);
            btnSifirla.Font = Theme.Yazi(8.25F, FontStyle.Bold);
            picAxtar.Image = Theme.IkonRengi("menu_search.png", Theme.TextMuted, 14);

            Theme.GridStill(dgvOxucular);
            Theme.BosCedvelMesaji(dgvOxucular, () =>
                Veriler.Oxucular.Count == 0
                    ? "Hələ oxucu qeydiyyatı yoxdur. Soldakı formadan ilk oxucunu əlavə edin."
                    : "Axtarışa uyğun oxucu tapılmadı.");

            dtpQeydiyyat.MaxDate = DateTime.Today;
            dtpQeydiyyat.MinDate = new DateTime(1950, 1, 1);

            TemizleForm();
            hazir = true;
            GridDoldur();
        }

        private void OxucularForm_KeyDown(object sender, KeyEventArgs e)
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
        private void TemizleForm()
        {
            redakteId = null;
            lblFormTitle.Text = "Yeni oxucu";
            txtAd.Text = "";
            txtTelefon.Text = "";
            txtEmail.Text = "";
            txtUnvan.Text = "";
            txtQeyd.Text = "";
            dtpQeydiyyat.Value = DateTime.Today;
            errorProvider1.Clear();

            if (dgvOxucular.SelectedRows.Count > 0 || dgvOxucular.CurrentCell != null)
            {
                bool kohneBayraq = gridYuklenir;
                gridYuklenir = true;
                dgvOxucular.ClearSelection();
                dgvOxucular.CurrentCell = null;
                gridYuklenir = kohneBayraq;
            }
        }

        private void OxucuFormaYukle(Oxucu o)
        {
            redakteId = o.Id;
            lblFormTitle.Text = "Oxucunu redaktə et  ·  " + o.Bilet;
            txtAd.Text = o.Ad ?? "";
            txtTelefon.Text = o.Telefon ?? "";
            txtEmail.Text = o.Email ?? "";
            txtUnvan.Text = o.Unvan ?? "";
            txtQeyd.Text = o.Qeyd ?? "";

            DateTime q = o.Qeydiyyat;
            if (q < dtpQeydiyyat.MinDate) q = dtpQeydiyyat.MinDate;
            if (q > dtpQeydiyyat.MaxDate) q = dtpQeydiyyat.MaxDate;
            dtpQeydiyyat.Value = q;

            errorProvider1.Clear();
        }

        // ===================== CƏDVƏL VƏ AXTARIŞ =====================
        private void txtAxtar_TextChanged(object sender, EventArgs e)
        {
            if (!hazir) return;
            GridDoldur();
        }

        private void btnSifirla_Click(object sender, EventArgs e)
        {
            txtAxtar.Text = "";
            GridDoldur();
        }

        private void GridDoldur()
        {
            gridYuklenir = true;
            dgvOxucular.Rows.Clear();

            string axtar = txtAxtar.Text.Trim();
            var siyahi = Veriler.Oxucular.AsEnumerable();
            if (axtar.Length > 0)
            {
                siyahi = siyahi.Where(o =>
                    (o.Ad ?? "").IndexOf(axtar, StringComparison.CurrentCultureIgnoreCase) >= 0 ||
                    (o.Bilet ?? "").IndexOf(axtar, StringComparison.CurrentCultureIgnoreCase) >= 0 ||
                    (o.Telefon ?? "").IndexOf(axtar, StringComparison.CurrentCultureIgnoreCase) >= 0 ||
                    (o.Email ?? "").IndexOf(axtar, StringComparison.CurrentCultureIgnoreCase) >= 0 ||
                    (o.Unvan ?? "").IndexOf(axtar, StringComparison.CurrentCultureIgnoreCase) >= 0);
            }

            var netice = siyahi.OrderBy(o => o.Id).ToList();
            foreach (var o in netice)
            {
                int aktiv = Veriler.OxucuAktivSayi(o.Id);
                int cem = Veriler.OxucuVerilisSayi(o.Id);
                int idx = dgvOxucular.Rows.Add(o.Bilet, o.Ad, o.Telefon, o.Email,
                    Theme.QisaTarix(o.Qeydiyyat), aktiv, cem);
                dgvOxucular.Rows[idx].Tag = o.Id;
                if (!string.IsNullOrWhiteSpace(o.Qeyd))
                    dgvOxucular.Rows[idx].Cells[colAd.Index].ToolTipText = o.Qeyd;
            }

            if (dgvOxucular.Rows.Count > 0)
            {
                dgvOxucular.ClearSelection();
                dgvOxucular.CurrentCell = null;
            }

            int aktivOxucu = netice.Count(o => Veriler.OxucuAktivSayi(o.Id) > 0);
            string say = "Cəmi " + netice.Count + " oxucu";
            if (netice.Count != Veriler.Oxucular.Count)
                say = netice.Count + " / " + Veriler.Oxucular.Count + " oxucu göstərilir";
            say += "  ·  Aktiv oxucu: " + aktivOxucu;
            lblSay.Text = say;

            gridYuklenir = false;
        }

        private void dgvOxucular_SelectionChanged(object sender, EventArgs e)
        {
            if (gridYuklenir) return;
            if (dgvOxucular.SelectedRows.Count == 0) return;
            DataGridViewRow row = dgvOxucular.SelectedRows[0];
            if (row.Tag == null) return;

            Oxucu o = Veriler.OxucuTap((int)row.Tag);
            if (o != null) OxucuFormaYukle(o);
        }

        private void dgvOxucular_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.Value == null) return;
            if (e.ColumnIndex == colAktiv.Index)
            {
                int say;
                bool ok = int.TryParse(Convert.ToString(e.Value), out say);
                e.CellStyle.ForeColor = ok && say > 0 ? Theme.PrimaryText : Theme.TextMuted;
                e.CellStyle.SelectionForeColor = e.CellStyle.ForeColor;
            }
            else if (e.ColumnIndex == colCemi.Index)
            {
                e.CellStyle.ForeColor = Theme.TextMuted;
                e.CellStyle.SelectionForeColor = Theme.TextMuted;
            }
        }

        // ===================== YOXLAMA =====================
        private static string Raqemler(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            return new string(s.Where(char.IsDigit).ToArray());
        }

        private bool FormuYoxla(out string xeta)
        {
            errorProvider1.Clear();
            xeta = "";

            string ad = txtAd.Text.Trim();
            if (ad.Length < 3)
            {
                xeta = "Oxucunun ad və soyadı ən azı 3 simvol olmalıdır.";
                errorProvider1.SetError(txtAd, xeta);
                txtAd.Focus();
                return false;
            }
            string tel = txtTelefon.Text.Trim();
            if (Raqemler(tel).Length < 7)
            {
                xeta = "Telefon nömrəsi düzgün deyil. Ən azı 7 rəqəm olmalıdır (məs. +994 50 123 45 67).";
                errorProvider1.SetError(txtTelefon, xeta);
                txtTelefon.Focus();
                return false;
            }
            string email = txtEmail.Text.Trim();
            if (email.Length > 0)
            {
                int at = email.IndexOf('@');
                if (at <= 0 || at != email.LastIndexOf('@') || at >= email.Length - 3 || email.IndexOf('.', at) < at + 2)
                {
                    xeta = "E-poçt ünvanı düzgün formatda deyil (məs. ad.soyad@mail.az).";
                    errorProvider1.SetError(txtEmail, xeta);
                    txtEmail.Focus();
                    return false;
                }
            }
            if (dtpQeydiyyat.Value.Date > DateTime.Today)
            {
                xeta = "Qeydiyyat tarixi gələcək tarix ola bilməz.";
                errorProvider1.SetError(dtpQeydiyyat, xeta);
                dtpQeydiyyat.Focus();
                return false;
            }
            return true;
        }

        private bool TekrarVarmi(string ad, string telefon, int? ozId)
        {
            string telReq = Raqemler(telefon);
            return Veriler.Oxucular.Any(o =>
                (ozId == null || o.Id != ozId.Value) &&
                string.Equals((o.Ad ?? "").Trim(), ad, StringComparison.CurrentCultureIgnoreCase) &&
                Raqemler(o.Telefon) == telReq);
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
            string tel = txtTelefon.Text.Trim();
            if (TekrarVarmi(ad, tel, null))
            {
                Xeta("Bu ad və telefonla oxucu artıq qeydiyyatdadır.");
                return;
            }

            try
            {
                Oxucu o = new Oxucu
                {
                    Id = Veriler.YeniOxucuId(),
                    Ad = ad,
                    Telefon = tel,
                    Email = txtEmail.Text.Trim(),
                    Unvan = txtUnvan.Text.Trim(),
                    Qeydiyyat = dtpQeydiyyat.Value.Date,
                    Qeyd = txtQeyd.Text.Trim()
                };
                Veriler.Oxucular.Add(o);
                Veriler.SaxlaOxucular();

                TemizleForm();
                GridDoldur();
                Melumat("Oxucu qeydiyyata alındı.\n\nOxucu bileti: " + o.Bilet + "\nAd: " + o.Ad);
            }
            catch (Exception ex)
            {
                Xeta("Oxucu əlavə edilərkən xəta baş verdi:\n" + ex.Message);
            }
        }

        private void btnYenile_Click(object sender, EventArgs e)
        {
            if (redakteId == null)
            {
                Melumat("Redaktə etmək üçün əvvəlcə cədvəldən oxucu seçin.");
                return;
            }

            Oxucu o = Veriler.OxucuTap(redakteId.Value);
            if (o == null)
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
            string tel = txtTelefon.Text.Trim();
            if (TekrarVarmi(ad, tel, o.Id))
            {
                Xeta("Bu ad və telefonla başqa oxucu artıq qeydiyyatdadır.");
                return;
            }

            try
            {
                o.Ad = ad;
                o.Telefon = tel;
                o.Email = txtEmail.Text.Trim();
                o.Unvan = txtUnvan.Text.Trim();
                o.Qeydiyyat = dtpQeydiyyat.Value.Date;
                o.Qeyd = txtQeyd.Text.Trim();
                Veriler.SaxlaOxucular();

                TemizleForm();
                GridDoldur();
                Melumat("«" + o.Ad + "» oxucusunun məlumatları yeniləndi.");
            }
            catch (Exception ex)
            {
                Xeta("Oxucu yenilənərkən xəta baş verdi:\n" + ex.Message);
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (redakteId == null)
            {
                Melumat("Silmək üçün əvvəlcə cədvəldən oxucu seçin.");
                return;
            }

            Oxucu o = Veriler.OxucuTap(redakteId.Value);
            if (o == null)
            {
                TemizleForm();
                GridDoldur();
                return;
            }

            // Qadağa: veriliş tarixçəsi olan oxucu silinə bilməz
            if (Veriler.OxucuVerilisdəVarmi(o.Id))
            {
                SystemSounds.Hand.Play();
                MessageBox.Show(this,
                    "«" + o.Ad + "» (" + o.Bilet + ") oxucusunun veriliş tarixçəsi var və buna görə silinə bilməz.\n\n" +
                    "Kitabxana uçotunu qorumaq üçün tarixçəsi olan oxucu kartları silinmir.",
                    "Silinmir", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int aktiv = Veriler.OxucuAktivSayi(o.Id);
            if (aktiv > 0)
            {
                SystemSounds.Hand.Play();
                MessageBox.Show(this,
                    "«" + o.Ad + "» oxucusunun üzərində " + aktiv + " aktiv kitab var. Əvvəlcə kitablar qaytarılmalıdır.",
                    "Silinmir", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var cavab = MessageBox.Show(this,
                "«" + o.Ad + "» (" + o.Bilet + ") oxucu kartı silinsinmi?",
                "Silməyə təsdiq", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
            if (cavab != DialogResult.Yes) return;

            try
            {
                Veriler.Oxucular.Remove(o);
                Veriler.SaxlaOxucular();

                TemizleForm();
                GridDoldur();
            }
            catch (Exception ex)
            {
                Xeta("Oxucu silinərkən xəta baş verdi:\n" + ex.Message);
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
            MessageBox.Show(this, metn, "Oxucular", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
