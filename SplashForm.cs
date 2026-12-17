using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Threading;
using System.Windows.Forms;

namespace ElektronKitabxanaSistemi
{
    /// <summary>
    /// Girişdən sonra göstərilən yüklənmə pəncərəsi (440x330) — "Emerald Shelf" üslubu.
    /// Perqament fon üzərində loqo, serif başlıq, məxmər yaşıl məxmər progress zolağı
    /// (Panel.Paint ilə əl ilə çəkilir) və Timer vasitəsilə dəyişən status mətnləri.
    /// </summary>
    public partial class SplashForm : Form
    {
        private int faiz = 0;   // 0..100

        public SplashForm()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
        }

        private void SplashForm_Load(object sender, EventArgs e)
        {
            picLogo.Image = Theme.Sekil("logo.png");
            Theme.Cerceve(this, 22);
            Theme.CiftBufer(pnlProgress);
            faiz = 0;
            lblFaiz.Text = "0%";
            timer1.Start();
        }

        private void SplashForm_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Theme.Bg);

            // Yüngül dekorativ halqalar
            using (var q = new Pen(Color.FromArgb(34, Theme.Primary), 1.2f))
            {
                g.DrawEllipse(q, 318, -90, 190, 190);
                g.DrawEllipse(q, -70, 214, 160, 160);
            }
            using (var firca = new SolidBrush(Color.FromArgb(190, Theme.Accent)))
            {
                g.FillEllipse(firca, 356, 44, 5, 5);
                g.FillEllipse(firca, 52, 70, 4, 4);
            }
        }

        private void pnlProgress_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int w = pnlProgress.Width;
            int h = pnlProgress.Height;

            // Boş zolaq
            using (var yol = Theme.YuvarlaqYol(new Rectangle(0, 0, w, h), h / 2))
            using (var firca = new SolidBrush(Theme.SoftGrayBg))
                g.FillPath(firca, yol);

            // Dolu zolaq (məxmər yaşıl gradient)
            int dolu = (int)Math.Round(w * (faiz / 100.0));
            if (dolu > 0)
            {
                if (dolu < h) dolu = h;
                using (var yol = Theme.YuvarlaqYol(new Rectangle(0, 0, dolu, h), h / 2))
                using (var grad = new LinearGradientBrush(new Rectangle(0, 0, w, h),
                    Color.FromArgb(22, 150, 108), Color.FromArgb(15, 116, 84), 0f))
                {
                    g.FillPath(grad, yol);
                }
                // İşıqlı nöqtə (zolağın ucunda)
                using (var firca = new SolidBrush(Color.FromArgb(140, 255, 255, 255)))
                    g.FillEllipse(firca, dolu - 9, 2, 5, 5);
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            faiz += 3;
            if (faiz >= 100)
            {
                faiz = 100;
                lblFaiz.Text = "100%";
                lblStatus.Text = "Hazırdır!";
                pnlProgress.Invalidate();
                timer1.Stop();
                Application.DoEvents();
                Thread.Sleep(170);
                this.Close();
                return;
            }

            lblFaiz.Text = faiz + "%";
            if (faiz < 35) lblStatus.Text = "Kitab kataloqu hazırlanır...";
            else if (faiz < 65) lblStatus.Text = "Oxucu kartları yoxlanılır...";
            else if (faiz < 90) lblStatus.Text = "Veriliş jurnalı açılır...";
            else lblStatus.Text = "Hazırlanır...";
            pnlProgress.Invalidate();
        }
    }
}
