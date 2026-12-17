using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace ElektronKitabxanaSistemi
{
    /// <summary>
    /// Kitab veriliş qəbzi pəncərəsi (560x640): ağ "kağız" kartında Consolas şrifti ilə
    /// qəbz mətni, çap (PrintDocument + PrintPreviewDialog) və TXT faylı kimi saxlama.
    /// Parametrsiz konstruktor son verilişin qəbzini, siyahı qəbul edən konstruktor isə
    /// Veriler.QebzSetirleri(verilis) nəticəsini göstərir.
    /// </summary>
    public partial class QebzForm : Form
    {
        private List<string> setirler = new List<string>();
        private readonly PrintDocument printDoc = new PrintDocument();
        private int capBaslangic = 0;
        private int sehifeNo = 1;
        private string faylAdi = "Qebz";

        /// <summary>Parametrsiz konstruktor: son verilişin qəbzini göstərir.</summary>
        public QebzForm()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
            CapHazirla();

            Verilis son = Veriler.Verilisler
                .OrderByDescending(v => v.VerilisTarixi)
                .ThenByDescending(v => v.Id)
                .FirstOrDefault();

            if (son != null)
            {
                setirler = Veriler.QebzSetirleri(son);
            }
            else
            {
                setirler = new List<string>
                {
                    "                 ELEKTRON KİTABXANA",
                    "               KİTAB VERİLİŞ QƏBZİ",
                    new string('=', 56),
                    "Hələ heç bir kitab verilişi qeydə alınmayıb.",
                    new string('=', 56)
                };
            }
        }

        /// <summary>Hazır qəbz sətirləri ilə qurucu (Veriler.QebzSetirleri nəticəsi).</summary>
        public QebzForm(List<string> setirler)
        {
            InitializeComponent();
            this.DoubleBuffered = true;
            CapHazirla();
            if (setirler != null) this.setirler = new List<string>(setirler);
        }

        private void CapHazirla()
        {
            printDoc.DocumentName = "Kitab veriliş qəbzi";
            printDoc.DefaultPageSettings.Margins = new Margins(70, 70, 60, 60);
            printDoc.BeginPrint += (s, e) => { capBaslangic = 0; sehifeNo = 1; };
            printDoc.PrintPage += PrintDoc_PrintPage;
        }

        // ===================== YÜKLƏNMƏ =====================
        private void QebzForm_Load(object sender, EventArgs e)
        {
            Theme.Cerceve(this, 18);
            Theme.KartCerceve(pnlPaper, 14);
            Theme.CiftBufer(pnlPaper);
            Theme.Yuvarla(btnX, 8);

            Theme.Dugme(btnCap, Theme.Primary, Color.White, 10);
            btnCap.Image = Theme.IkonRengi("menu_reports.png", Color.White, 16);
            btnCap.TextAlign = ContentAlignment.MiddleCenter;
            btnCap.ImageAlign = ContentAlignment.MiddleCenter;

            Theme.YumshakDugme(btnSaxla, Theme.AccentDark, Theme.AccentSoft, 10);
            btnSaxla.Image = Theme.IkonRengi("menu_backup.png", Theme.AccentDark, 16);
            btnSaxla.TextAlign = ContentAlignment.MiddleCenter;
            btnSaxla.ImageAlign = ContentAlignment.MiddleCenter;

            Theme.YumshakDugme(btnBagla, Theme.SoftGrayText, Theme.SoftGrayBg, 10);

            QebziYukle();
        }

        private void QebziYukle()
        {
            rtbQebz.Text = string.Join("\n", setirler);

            // Başlıq sətirləri (ilk iki sətir) mərkəzdə və qalın göstərilir
            if (rtbQebz.Lines.Length >= 2)
            {
                int uzunluq = rtbQebz.Lines[0].Length + 1 + rtbQebz.Lines[1].Length;
                rtbQebz.Select(0, uzunluq);
                rtbQebz.SelectionAlignment = HorizontalAlignment.Center;
                using (var fBasliq = new Font(Theme.MonoAilesi, 9.5F, FontStyle.Bold))
                {
                    rtbQebz.SelectionFont = fBasliq;
                }
                rtbQebz.Select(0, 0);
            }

            // Qəbz nömrəsini tapırıq (VX-YYYY-NNNN) — alt yazı və fayl adı üçün
            faylAdi = "Qebz";
            foreach (var s in setirler)
            {
                int i = s.IndexOf("VX-", StringComparison.OrdinalIgnoreCase);
                if (i < 0) continue;

                string nomre = "";
                for (int j = i; j < s.Length && !char.IsWhiteSpace(s[j]); j++) nomre += s[j];
                if (nomre.Length == 0) continue;

                faylAdi = "Qebz_" + nomre;
                lblAltBasliq.Text = "Qəbz № " + nomre + "  ·  çap edin və ya TXT faylı kimi saxlayın";
                break;
            }
        }

        private void QebzForm_KeyDown(object sender, KeyEventArgs e)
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

        private void btnX_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnX_MouseEnter(object sender, EventArgs e)
        {
            btnX.BackColor = Theme.DangerSoft;
            btnX.ForeColor = Theme.Danger;
        }

        private void btnX_MouseLeave(object sender, EventArgs e)
        {
            btnX.BackColor = Theme.Surface;
            btnX.ForeColor = Theme.TextMuted;
        }

        private void btnBagla_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // ===================== ÇAP =====================
        private void btnCap_Click(object sender, EventArgs e)
        {
            try
            {
                using (var dlg = new PrintPreviewDialog())
                {
                    dlg.Document = printDoc;
                    dlg.Text = "Qəbz — çap önizləməsi";
                    dlg.Width = 920;
                    dlg.Height = 720;
                    dlg.StartPosition = FormStartPosition.CenterParent;
                    dlg.UseAntiAlias = true;
                    dlg.ShowIcon = false;
                    dlg.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(this,
                    "Çap önizləməsi açıla bilmədi.\n\n" + ex.Message +
                    "\n\nQeyd: kompüterdə printer quraşdırılmayıbsa çap mümkün olmaya bilər. Qəbzi TXT kimi saxlaya bilərsiniz.",
                    "Çap xətası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void PrintDoc_PrintPage(object sender, PrintPageEventArgs e)
        {
            e.Graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;

            using (var fBasliq = new Font(Theme.MonoAilesi, 11F, FontStyle.Bold))
            using (var fMetn = new Font(Theme.MonoAilesi, 9.5F))
            using (var fAlt = new Font(Theme.MonoAilesi, 8F))
            using (var firca = new SolidBrush(Theme.PrintText))
            using (var qXett = new Pen(Theme.PrintLine, 1F))
            using (var orta = new StringFormat { Alignment = StringAlignment.Center })
            {
                float sol = e.MarginBounds.Left;
                float y = e.MarginBounds.Top;
                float altHed = e.MarginBounds.Bottom - 34;

                int i = capBaslangic;
                while (i < setirler.Count)
                {
                    string s = setirler[i];
                    bool basliq = i < 2;
                    Font f = basliq ? fBasliq : fMetn;
                    float h = f.GetHeight(e.Graphics) + (basliq ? 4F : 1F);
                    if (y + h > altHed) break;
                    e.Graphics.DrawString(s, f, firca, sol, y);
                    y += h;
                    i++;
                }

                bool sonSehife = i >= setirler.Count;
                capBaslangic = i;
                e.HasMorePages = !sonSehife;

                // Alt hissə: ayırıcı xətt və səhifə nömrəsi
                float altY = e.MarginBounds.Bottom - 26;
                e.Graphics.DrawLine(qXett, sol, altY, sol + e.MarginBounds.Width, altY);
                string altMetn = "Elektron Kitabxana Sistemi  ·  " + faylAdi + "  ·  Səhifə " + sehifeNo;
                e.Graphics.DrawString(altMetn, fAlt, firca,
                    new RectangleF(sol, altY + 5, e.MarginBounds.Width, 18), orta);
                sehifeNo++;
            }
        }

        // ===================== TXT KİMİ SAXLAMA =====================
        private void btnSaxla_Click(object sender, EventArgs e)
        {
            using (var dlg = new SaveFileDialog())
            {
                dlg.Title = "Qəbzi TXT faylı kimi saxla";
                dlg.Filter = "Mətn faylı (*.txt)|*.txt";
                dlg.FileName = faylAdi + ".txt";
                dlg.OverwritePrompt = true;
                try { dlg.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments); } catch { }
                if (dlg.ShowDialog(this) != DialogResult.OK) return;

                try
                {
                    File.WriteAllLines(dlg.FileName, setirler, new UTF8Encoding(false));
                    MessageBox.Show(this,
                        "Qəbz TXT faylı kimi saxlanıldı:\n\n" + dlg.FileName,
                        "Qəbz saxlanıldı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this,
                        "Fayl yazıla bilmədi:\n" + ex.Message,
                        "Saxlama xətası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
