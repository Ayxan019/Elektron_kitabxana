using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Media;
using System.Windows.Forms;

namespace ElektronKitabxanaSistemi
{
    /// <summary>
    /// "Verilişlər" bölməsi (1220x740): solda kitab verilişi forması
    /// (oxucu, rəfdə olan kitab, müddət, hesablanmış qaytarma tarixi, qeyd),
    /// sağda axtarış və status süzgəcli veriliş jurnalı; qəbz/çap və qaytarma düymələri.
    /// </summary>
    public partial class VerilislerForm : Form
    {
        /// <summary>ComboBox elementləri üçün kiçik köməkçi sinif (Id + göstərilən mətn).</summary>
        private class Secim
        {
            public int Id;
            public string Metn;
            public Secim(int id, string metn) { Id = id; Metn = metn; }
            public override string ToString() { return Metn; }
        }

        private bool hazir = false;
        private bool gridYuklenir = false;

        /// <summary>Pəncərə açılarkən tətbiq olunacaq status süzgəci (məs. "Gecikənlər").</summary>
        public string BaslangicFilter { get; set; } = null;

        public VerilislerForm()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
        }

        // ===================== YÜKLƏNMƏ =====================
        private void VerilislerForm_Load(object sender, EventArgs e)
        {
            Theme.Cerceve(this, 18);
            Theme.KartCerceve(pnlIssue, 16);
            Theme.KartCerceve(pnlList, 16);
            Theme.CiftBufer(pnlIssue);
            Theme.CiftBufer(pnlList);
            Theme.Yuvarla(pnlKitabInfo, 10);
            Theme.Yuvarla(pnlQaytarma, 10);
            Theme.Yuvarla(pnlQeydQutusu, 10);
            Theme.Yuvarla(btnBagla, 8);

            Theme.Dugme(btnVer, Theme.Primary, Color.White, 12);
            btnVer.Image = Theme.IkonRengi("menu_loans.png", Color.White, 18);
            btnVer.TextAlign = ContentAlignment.MiddleCenter;
            btnVer.ImageAlign = ContentAlignment.MiddleCenter;
            btnVer.Padding = new Padding(0);

            Theme.YumshakDugme(btnQebz, Theme.AccentDark, Theme.AccentSoft, 10);
            btnQebz.Font = Theme.Yazi(9.5F, FontStyle.Bold);
            btnQebz.Image = Theme.IkonRengi("menu_reports.png", Theme.AccentDark, 16);

            Theme.YumshakDugme(btnQaytar, Theme.PrimaryText, Theme.PrimarySoft, 10);
            btnQaytar.Font = Theme.Yazi(9.5F, FontStyle.Bold);
            btnQaytar.Image = Theme.IkonRengi("menu_return.png", Theme.PrimaryText, 16);

            Theme.YumshakDugme(btnSifirla, Theme.SoftGrayText, Theme.SoftGrayBg, 8);
            btnSifirla.Font = Theme.Yazi(8.25F, FontStyle.Bold);
            picAxtar.Image = Theme.IkonRengi("menu_search.png", Theme.TextMuted, 14);

            Theme.GridStill(dgvVerilisler);
            Theme.BosCedvelMesaji(dgvVerilisler, () =>
                Veriler.Verilisler.Count == 0
                    ? "Hələ kitab verilişi yoxdur. Soldakı formadan ilk kitabı verin."
                    : "Axtarışa və ya status süzgəcinə uyğun veriliş tapılmadı.");

            // Tarix sahəsi: keçmiş tarixə geriyə veriliş mümkündür, gələcək tarix yox
            dtpVerilis.MinDate = DateTime.Today.AddYears(-2);
            dtpVerilis.MaxDate = DateTime.Today;
            dtpVerilis.Value = DateTime.Today;

            cmbStatus.Items.Clear();
            cmbStatus.Items.AddRange(Veriler.StatusFilterleri);
            cmbStatus.SelectedIndex = 0;

            ComboDoldur(null);
            hazir = true;

            if (!string.IsNullOrEmpty(BaslangicFilter) && cmbStatus.Items.Contains(BaslangicFilter))
                cmbStatus.SelectedItem = BaslangicFilter;
            else
                cmbStatus.SelectedIndex = 0;

            VerilisNomreYenile();
            QaytarmaYenile();
            GridDoldur();
        }

        private void VerilislerForm_KeyDown(object sender, KeyEventArgs e)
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

        // ===================== COMBO VE MƏLUMAT YENİLƏMƏSİ =====================
        /// <summary>Oxucu və mövcud kitab siyahılarını yenidən doldurur.</summary>
        private void ComboDoldur(int? seciliOxucuId)
        {
            bool kohneHazir = hazir;
            hazir = false;

            cmbOxucu.BeginUpdate();
            cmbOxucu.Items.Clear();
            foreach (var o in Veriler.Oxucular.OrderByDescending(x => x.Id))
                cmbOxucu.Items.Add(new Secim(o.Id, o.Bilet + "  —  " + o.Ad));
            cmbOxucu.EndUpdate();
            cmbOxucu.SelectedIndex = -1;
            if (seciliOxucuId.HasValue)
            {
                for (int i = 0; i < cmbOxucu.Items.Count; i++)
                {
                    if (((Secim)cmbOxucu.Items[i]).Id == seciliOxucuId.Value)
                    {
                        cmbOxucu.SelectedIndex = i;
                        break;
                    }
                }
            }

            cmbKitab.BeginUpdate();
            cmbKitab.Items.Clear();
            foreach (var k in Veriler.Kitablar.Where(x => x.Movcud > 0).OrderBy(x => x.Ad))
                cmbKitab.Items.Add(new Secim(k.Id, k.Kod + "  —  " + k.Ad + "   (" + k.Movcud + " rəfdə)"));
            cmbKitab.EndUpdate();
            cmbKitab.SelectedIndex = -1;

            hazir = kohneHazir;
            KitabMelumatYenile();
        }

        private void cmbKitab_SelectedIndexChanged(object sender, EventArgs e)
        {
            KitabMelumatYenile();
            if (hazir) errorProvider1.SetError(cmbKitab, "");
        }

        /// <summary>Seçilmiş kitab haqqında qısa məlumat qutusunu doldurur.</summary>
        private void KitabMelumatYenile()
        {
            Secim s = cmbKitab.SelectedItem as Secim;
            if (s == null)
            {
                lblKitabInfo.Text = "Kitab seçin — burada müəllif, janr və rəfdə qalan nüsxə sayı göstəriləcək.";
                lblKitabInfo.ForeColor = Theme.TextSoft;
                return;
            }

            Kitab k = Veriler.KitabTap(s.Id);
            if (k == null)
            {
                lblKitabInfo.Text = "Kitab tapılmadı.";
                lblKitabInfo.ForeColor = Theme.TextMuted;
                return;
            }

            lblKitabInfo.ForeColor = Theme.TextSoft;
            lblKitabInfo.Text = k.Kod + "  ·  " + k.Muellif + "  ·  " + k.Il + "\n" +
                                "Janr: " + k.Janr + "  ·  " + k.Sehife + " səhifə\n" +
                                "Rəfdə: " + k.Movcud + " / " + k.Nusxe + " nüsxə" + (k.ElektronVarmi ? "  ·  E-nüsxə var" : "");
        }

        private void VerilisNomreYenile()
        {
            lblVerilisNomre.Text = "Növbəti qəbz nömrəsi:  " + Veriler.NomreYarat();
        }

        private void Muddet_Deyisdi(object sender, EventArgs e)
        {
            if (!hazir) return;
            QaytarmaYenile();
        }

        /// <summary>Veriliş tarixi + müddət əsasında qaytarma tarixini hesablayıb göstərir.</summary>
        private void QaytarmaYenile()
        {
            DateTime bas = dtpVerilis.Value.Date;
            int gun = (int)nudGun.Value;
            DateTime son = bas.AddDays(gun).AddHours(18);

            lblQaytarma.ForeColor = Theme.AccentDark;
            lblQaytarma.Text = Theme.QisaTarix(son) + "  ·  saat 18:00";
            if (son < DateTime.Now)
            {
                lblQaytarma.ForeColor = Theme.Danger;
                lblQaytarma.Text += "  (vaxt keçib)";
            }
        }

        // ===================== CƏDVƏL VƏ SÜZGƏCLƏR =====================
        private void Filter_Deyisdi(object sender, EventArgs e)
        {
            if (!hazir) return;
            GridDoldur();
        }

        private void btnSifirla_Click(object sender, EventArgs e)
        {
            txtAxtar.Text = "";
            cmbStatus.SelectedIndex = 0;
            GridDoldur();
        }

        private void GridDoldur()
        {
            gridYuklenir = true;
            dgvVerilisler.Rows.Clear();

            string axtar = txtAxtar.Text.Trim();
            string status = cmbStatus.SelectedItem as string ?? "Hamısı";
            var siyahi = Veriler.Verilisler.AsEnumerable();

            if (status != "Hamısı")
                siyahi = siyahi.Where(v => Veriler.StatusUygundur(v, status));

            if (axtar.Length > 0)
            {
                siyahi = siyahi.Where(v =>
                    (v.Nomre ?? "").IndexOf(axtar, StringComparison.CurrentCultureIgnoreCase) >= 0 ||
                    v.OxucuAd.IndexOf(axtar, StringComparison.CurrentCultureIgnoreCase) >= 0 ||
                    v.KitabAd.IndexOf(axtar, StringComparison.CurrentCultureIgnoreCase) >= 0 ||
                    Veriler.OxucuBilet(v.OxucuId).IndexOf(axtar, StringComparison.CurrentCultureIgnoreCase) >= 0 ||
                    Veriler.KitabKod(v.KitabId).IndexOf(axtar, StringComparison.CurrentCultureIgnoreCase) >= 0);
            }

            var netice = siyahi.OrderByDescending(v => v.VerilisTarixi).ThenByDescending(v => v.Id).ToList();
            foreach (var v in netice)
            {
                int idx = dgvVerilisler.Rows.Add(v.Nomre, v.OxucuAd, v.KitabAd,
                    Theme.QisaTarix(v.VerilisTarixi), Theme.QisaTarix(v.QaytarmaTarixi), v.StatusMetni);
                DataGridViewRow row = dgvVerilisler.Rows[idx];
                row.Tag = v.Id;

                string ipucu = "Qəbz №: " + v.Nomre +
                               "\nVerilib: " + v.VerilisTarixi.ToString("dd.MM.yyyy HH:mm") +
                               "\nQaytarma: " + v.QaytarmaTarixi.ToString("dd.MM.yyyy") + " (saat 18:00-dək)";
                if (v.Qaytarildi && v.Faktiki.HasValue)
                    ipucu += "\nQaytarılıb: " + v.Faktiki.Value.ToString("dd.MM.yyyy HH:mm");
                if (!string.IsNullOrWhiteSpace(v.Qeyd))
                    ipucu += "\nQeyd: " + v.Qeyd;
                row.Cells[colOxucu.Index].ToolTipText = ipucu;
                row.Cells[colKitab.Index].ToolTipText = ipucu;
            }

            if (dgvVerilisler.Rows.Count > 0)
            {
                dgvVerilisler.ClearSelection();
                dgvVerilisler.CurrentCell = null;
            }

            int cemi = netice.Count;
            int qaytarilan = netice.Count(v => v.Qaytarildi);
            int geciken = netice.Count(v => v.Gecikib);
            int aktiv = cemi - qaytarilan - geciken;

            string say = "Cəmi " + cemi + " veriliş";
            if (cemi != Veriler.Verilisler.Count)
                say = cemi + " / " + Veriler.Verilisler.Count + " veriliş göstərilir";
            say += "  ·  Verilib: " + aktiv + "  ·  Gecikib: " + geciken + "  ·  Qaytarılıb: " + qaytarilan;
            lblSay.Text = say;

            gridYuklenir = false;
            DugmeleriYenile();
        }

        private void dgvVerilisler_SelectionChanged(object sender, EventArgs e)
        {
            if (gridYuklenir) return;
            DugmeleriYenile();
        }

        private void dgvVerilisler_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.Value == null) return;
            if (e.ColumnIndex != colStatus.Index) return;

            string metn = Convert.ToString(e.Value);
            Color reng;
            if (metn.StartsWith("Qaytarılıb")) reng = Theme.PrimaryText;
            else if (metn.StartsWith("Gecikib")) reng = Theme.Danger;
            else reng = Theme.BlueText;

            e.CellStyle.ForeColor = reng;
            e.CellStyle.SelectionForeColor = reng;
        }

        private void dgvVerilisler_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            QebziAc();
        }

        // ===================== SEÇİM VƏ DÜYMƏ VƏZİYYƏTLƏRİ =====================
        private Verilis SeciliVerilis()
        {
            if (dgvVerilisler.SelectedRows.Count == 0) return null;
            DataGridViewRow row = dgvVerilisler.SelectedRows[0];
            if (row.Tag == null) return null;
            return Veriler.VerilisTap((int)row.Tag);
        }

        private void DugmeleriYenile()
        {
            Verilis v = SeciliVerilis();
            bool secili = v != null;
            bool aktiv = v != null && !v.Qaytarildi;

            btnQebz.Enabled = secili;
            btnQebz.ForeColor = secili ? Theme.AccentDark : Theme.TextMuted;
            btnQaytar.Enabled = aktiv;
            btnQaytar.ForeColor = aktiv ? Theme.PrimaryText : Theme.TextMuted;
        }

        /// <summary>Cədvəldə verilmiş Id-li verilişi seçir.</summary>
        private void SeciliEt(int verilisId)
        {
            gridYuklenir = true;
            foreach (DataGridViewRow r in dgvVerilisler.Rows)
            {
                if (r.Tag != null && (int)r.Tag == verilisId)
                {
                    r.Selected = true;
                    try
                    {
                        dgvVerilisler.CurrentCell = r.Cells[0];
                        dgvVerilisler.FirstDisplayedScrollingRowIndex = r.Index;
                    }
                    catch { }
                    break;
                }
            }
            gridYuklenir = false;
            DugmeleriYenile();
        }

        // ===================== KİTAB VERİLİŞİ =====================
        private void btnVer_Click(object sender, EventArgs e)
        {
            if (!hazir) return;
            errorProvider1.Clear();

            Secim oxucuSecim = cmbOxucu.SelectedItem as Secim;
            Secim kitabSecim = cmbKitab.SelectedItem as Secim;

            if (oxucuSecim == null)
            {
                errorProvider1.SetError(cmbOxucu, "Oxucu seçilməyib.");
                Xeta("Kitab vermək üçün əvvəlcə oxucunu seçin.");
                cmbOxucu.Focus();
                return;
            }
            if (kitabSecim == null)
            {
                errorProvider1.SetError(cmbKitab, "Kitab seçilməyib.");
                Xeta("Kitab vermək üçün rəfdə olan kitabı seçin.");
                cmbKitab.Focus();
                return;
            }

            Oxucu o = Veriler.OxucuTap(oxucuSecim.Id);
            Kitab k = Veriler.KitabTap(kitabSecim.Id);
            if (o == null || k == null)
            {
                Xeta("Seçilmiş oxucu və ya kitab tapılmadı. Siyahılar yeniləndi.");
                ComboDoldur(null);
                GridDoldur();
                return;
            }

            // Qadağa: rəfdə nüsxə qalmayıbsa kitab verilə bilməz
            if (k.Movcud <= 0)
            {
                Xeta("«" + k.Ad + "» kitabının rəfdə nüsxəsi qalmayıb.\nHazırda bütün nüsxələr oxuculardadır.");
                ComboDoldur(o.Id);
                return;
            }

            // Eyni oxucuya eyni kitabın aktiv verilişi təkrar edilmir
            if (Veriler.Verilisler.Any(v => !v.Qaytarildi && v.OxucuId == o.Id && v.KitabId == k.Id))
            {
                Xeta("«" + k.Ad + "» kitabı artıq «" + o.Ad + "» oxucusuna verilib və hələ qaytarılmayıb.\nEyni kitabın ikinci nüsxəsi eyni oxucuya verilmir.");
                return;
            }

            // Bir oxucuya eyni vaxtda ən çox 5 kitab
            int aktivSay = Veriler.OxucuAktivSayi(o.Id);
            if (aktivSay >= 5)
            {
                Xeta("«" + o.Ad + "» oxucusunun üzərində artıq " + aktivSay + " aktiv kitab var.\nBir oxucuya eyni vaxtda ən çox 5 kitab verilə bilər.");
                return;
            }

            DateTime secimTarix = dtpVerilis.Value.Date;
            int gun = (int)nudGun.Value;
            DateTime qaytarma = secimTarix.AddDays(gun).AddHours(18);

            if (qaytarma < DateTime.Now)
            {
                var xeb = MessageBox.Show(this,
                    "Hesablanmış qaytarma tarixi artıq keçmişdədir:\n" + Theme.QisaTarix(qaytarma) + " (saat 18:00).\n\n" +
                    "Veriliş dərhal «Gecikib» statusu ilə yaradılacaq. Davam edilsinmi?",
                    "Diqqət", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
                if (xeb != DialogResult.Yes) return;
            }

            try
            {
                DateTime verilisVaxti = secimTarix == DateTime.Today
                    ? DateTime.Now
                    : secimTarix.AddHours(DateTime.Now.Hour).AddMinutes(DateTime.Now.Minute);

                Verilis v = new Verilis
                {
                    Id = Veriler.YeniVerilisId(),
                    Nomre = Veriler.NomreYarat(),
                    KitabId = k.Id,
                    OxucuId = o.Id,
                    VerilisTarixi = verilisVaxti,
                    QaytarmaTarixi = qaytarma,
                    Qaytarildi = false,
                    Faktiki = null,
                    Qeyd = txtQeyd.Text.Trim()
                };

                Veriler.Verilisler.Add(v);
                try
                {
                    Veriler.SaxlaVerilisler();
                }
                catch
                {
                    Veriler.Verilisler.Remove(v);
                    throw;
                }

                // Formu növbəti veriliş üçün hazırla
                txtQeyd.Text = "";
                nudGun.Value = 14;
                dtpVerilis.Value = DateTime.Today;
                ComboDoldur(o.Id);
                VerilisNomreYenile();
                GridDoldur();
                SeciliEt(v.Id);
                QaytarmaYenile();

                // Qəbz pəncərəsi
                using (var q = new QebzForm(Veriler.QebzSetirleri(v)))
                {
                    q.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                Xeta("Veriliş yadda saxlanıla bilmədi:\n" + ex.Message);
                ComboDoldur(null);
                GridDoldur();
            }
        }

        // ===================== QAYTARMA VƏ QƏBZ =====================
        private void btnQaytar_Click(object sender, EventArgs e)
        {
            Verilis v = SeciliVerilis();
            if (v == null)
            {
                Melumat("Qaytarmaq üçün jurnaldan aktiv veriliş seçin.");
                return;
            }
            if (v.Qaytarildi)
            {
                Melumat("Bu veriliş artıq qaytarılıb.");
                return;
            }

            string mesaj = "«" + Veriler.KitabAd(v.KitabId) + "» kitabı " + v.OxucuAd +
                           " oxucusundan qaytarılsınmı?\n\nQəbz №: " + v.Nomre;
            if (v.Gecikib)
                mesaj += "\nDiqqət: gecikmə " + v.GecikmeGun + " gündür.";
            else if (v.QalanGun == 0)
                mesaj += "\nBu gün son qaytarma günüdür.";

            var cavab = MessageBox.Show(this, mesaj, "Kitabın qaytarılması",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
            if (cavab != DialogResult.Yes) return;

            try
            {
                Veriler.Qaytar(v);
            }
            catch (Exception ex)
            {
                Xeta("Qaytarma yadda saxlanıla bilmədi:\n" + ex.Message);
                return;
            }

            Secim oxucu = cmbOxucu.SelectedItem as Secim;
            int? oxucuId = oxucu != null ? (int?)oxucu.Id : null;

            ComboDoldur(oxucuId);
            GridDoldur();
            SeciliEt(v.Id);
            VerilisNomreYenile();
            QaytarmaYenile();

            string netice = "«" + Veriler.KitabAd(v.KitabId) + "» kitabı qaytarıldı.\nStatus: Qaytarılıb";
            if (v.GecikmeGun > 0) netice += "  (" + v.GecikmeGun + " gün gecikmə ilə)";
            else if (v.Faktiki.HasValue) netice += "\nQaytarılma vaxtı: " + v.Faktiki.Value.ToString("dd.MM.yyyy HH:mm");
            Melumat(netice);
        }

        private void btnQebz_Click(object sender, EventArgs e)
        {
            QebziAc();
        }

        private void QebziAc()
        {
            Verilis v = SeciliVerilis();
            if (v == null)
            {
                Melumat("Qəbzə baxmaq üçün jurnaldan veriliş seçin.");
                return;
            }
            using (var f = new QebzForm(Veriler.QebzSetirleri(v)))
            {
                f.ShowDialog(this);
            }
        }

        // ===================== MESAJ KÖMƏKÇİLƏRİ =====================
        private void Xeta(string metn)
        {
            SystemSounds.Hand.Play();
            MessageBox.Show(this, metn, "Yoxlama", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void Melumat(string metn)
        {
            MessageBox.Show(this, metn, "Verilişlər", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
