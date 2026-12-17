using System;
using System.Drawing;
using System.Media;
using System.Windows.Forms;

namespace ElektronKitabxanaSistemi
{
    /// <summary>
    /// "Layihə haqqında" formu (920x660): proqramın təsviri, imkanları və müəllif
    /// məlumatı RichTextBox-da formatlı göstərilir. Mətnin ölçüsü TrackBar (80–200%),
    /// rəngi ColorDialog, şrifti FontDialog ilə dəyişdirilir; səs testi və sıfırlama var.
    /// </summary>
    public partial class HaqqindaForm : Form
    {
        public HaqqindaForm()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
        }

        // ===================== YÜKLƏNMƏ =====================
        private void HaqqindaForm_Load(object sender, EventArgs e)
        {
            Theme.Cerceve(this, 18);
            Theme.KartCerceve(pnlCard, 16);
            Theme.CiftBufer(pnlCard);
            Theme.Yuvarla(pnlInfo, 10);
            Theme.Yuvarla(btnBagla, 8);

            Theme.YumshakDugme(btnReng, Theme.PrimaryText, Theme.PrimarySoft, 9);
            btnReng.Font = Theme.Yazi(8.75F, FontStyle.Bold);

            Theme.YumshakDugme(btnSrift, Theme.AccentDark, Theme.AccentSoft, 9);
            btnSrift.Font = Theme.Yazi(8.75F, FontStyle.Bold);

            Theme.YumshakDugme(btnSes, Theme.BlueText, Theme.BlueSoft, 9);
            btnSes.Font = Theme.Yazi(8.5F, FontStyle.Bold);

            Theme.YumshakDugme(btnReset, Theme.SoftGrayText, Theme.SoftGrayBg, 9);
            btnReset.Font = Theme.Yazi(8.5F, FontStyle.Bold);

            try { picLogo.Image = Theme.Sekil("logo.png", 60); } catch { }
            try { picKitab.Image = Theme.Sekil("kitab.png", 60); } catch { }

            BilgiYaz();
            trkZoom.Value = 10;
            rtbInfo.ZoomFactor = 1.0f;
            lblZoomDeyer.Text = "100%";
        }

        // ===================== ÇƏRÇİVƏSİZ PƏNCƏRƏ =====================
        private void HaqqindaForm_KeyDown(object sender, KeyEventArgs e)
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

        // ===================== MƏLUMAT MƏTNİ =====================
        private void BilgiYaz()
        {
            rtbInfo.Clear();
            rtbInfo.ForeColor = Theme.TextDark;
            rtbInfo.Font = Theme.Yazi(9.75F);

            // Başlıq (Palatino serif) və alt başlıq
            rtbInfo.SelectionFont = Theme.Basliq(15F, FontStyle.Bold);
            rtbInfo.SelectionColor = Theme.TextDark;
            rtbInfo.AppendText("Elektron Kitabxana Sistemi\n");

            rtbInfo.SelectionFont = Theme.Yazi(9F, FontStyle.Italic);
            rtbInfo.SelectionColor = Theme.TextMuted;
            rtbInfo.AppendText("Emerald Shelf (Zümrüd Rəf) — kitab rəfi estetikasından ilhamlanan müasir kitabxana idarəetmə proqramı\n\n");

            void Basliq(string metn)
            {
                rtbInfo.SelectionFont = Theme.Basliq(11.5F, FontStyle.Bold);
                rtbInfo.SelectionColor = Theme.PrimaryText;
                rtbInfo.AppendText(metn + "\n");
            }

            void Metn(string metn)
            {
                rtbInfo.SelectionFont = Theme.Yazi(9.75F, FontStyle.Regular);
                rtbInfo.SelectionColor = Theme.TextDark;
                rtbInfo.AppendText(metn + "\n");
            }

            Basliq("Layihənin məqsədi");
            Metn("C# Windows Forms və .NET 8 mühitində elektron kitabxananın kitab fondu, oxucu qeydiyyatı, kitab verilişi və qaytarılması, qəbz, hesabat və ehtiyat nüsxə proseslərini avtomatlaşdıran masaüstü proqramın hazırlanması.\n");

            Basliq("Əsas imkanlar");
            Metn("• Giriş ekranı: istifadəçi adı və şifrənin yoxlanması, ErrorProvider ilə xəta göstərilməsi və yüklənmə ekranı");
            Metn("• İdarəetmə paneli: canlı saat, 4 statistika kartı, kitab vitrini, rəf, son verilişlər, qaytarma növbəsi və sürətli əməliyyatlar");
            Metn("• Kitablar: əlavə etmə, redaktə, silmə, axtarış, janr və mövcudluq süzgəci, qablaq şəkli və elektron nüsxə faylı");
            Metn("• Oxucular: qeydiyyat, redaktə, silmə, axtarış, aktiv kitab sayı və ümumi veriliş tarixçəsi");
            Metn("• Verilişlər: kitabın verilməsi, qaytarılması, gecikmələrin avtomatik müəyyənləşdirilməsi, qəbzin çapı və TXT ixracı");
            Metn("• Hesabatlar: tarix aralığı, status və janr üzrə süzgəc, statistika kartları, GDI+ diaqramları, TXT ixracı və çoxsəhifəli çap");
            Metn("• Ehtiyat nüsxə: bütün məlumatların və faylların seçilmiş qovluğa yedəklənməsi");
            Metn("• Bütün məlumatlar proqramın yanındakı Data qovluğundakı mətn fayllarında saxlanılır\n");

            Basliq("Dizayn");
            Metn("Emerald Shelf dizaynı perqament çalarlı fon, ağ kartlar, tünd zümrüd yaşıl başlıq, zümrüd və tunc-qızılı vurğular, Palatino Linotype serif başlıqlar və proqramla çəkilən kitab qablaqları üzərində qurulub.\n");

            Basliq("İstifadə olunan WinForms alətləri");
            Metn("Form, Panel, Label, TextBox, RichTextBox, ComboBox, CheckBox, NumericUpDown, DateTimePicker, PictureBox, TrackBar, Button, DataGridView, Timer, ErrorProvider, OpenFileDialog, SaveFileDialog, FolderBrowserDialog, ColorDialog, FontDialog, PrintDocument, PrintPreviewDialog, MessageBox.\n");

            Basliq("Demo giriş");
            Metn("İstifadəçi adı:  admin        Şifrə:  1234");

            rtbInfo.SelectionStart = 0;
            rtbInfo.SelectionLength = 0;
        }

        // ===================== İDARƏETMƏLƏR =====================
        private void trkZoom_Scroll(object sender, EventArgs e)
        {
            // ZoomFactor mətni formatını itirmədən böyüdür/kiçildir (8 → 80%, 20 → 200%)
            rtbInfo.ZoomFactor = trkZoom.Value / 10f;
            lblZoomDeyer.Text = (trkZoom.Value * 10) + "%";
        }

        private void btnReng_Click(object sender, EventArgs e)
        {
            using (var cd = new ColorDialog())
            {
                cd.Color = rtbInfo.ForeColor;
                cd.FullOpen = true;
                if (cd.ShowDialog(this) == DialogResult.OK)
                {
                    rtbInfo.ForeColor = cd.Color;
                }
            }
        }

        private void btnSrift_Click(object sender, EventArgs e)
        {
            using (var fd = new FontDialog())
            {
                fd.Font = rtbInfo.SelectionFont ?? rtbInfo.Font;
                if (fd.ShowDialog(this) == DialogResult.OK)
                {
                    if (rtbInfo.SelectionLength > 0)
                        rtbInfo.SelectionFont = fd.Font;
                    else
                        rtbInfo.Font = fd.Font;
                }
            }
        }

        private void btnSes_Click(object sender, EventArgs e)
        {
            // Windows-un standart bildiriş səsi
            SystemSounds.Asterisk.Play();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            trkZoom.Value = 10;
            rtbInfo.ZoomFactor = 1.0f;
            lblZoomDeyer.Text = "100%";
            BilgiYaz();
        }
    }
}
