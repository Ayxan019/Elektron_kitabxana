using System;
using System.Windows.Forms;

namespace ElektronKitabxanaSistemi
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Verilər proqram başlayanda fayllardan oxunur (ilk dəfə fayl yoxdursa nümunə verilər yaradılır)
            Veriler.Yukle();

            using (var login = new LoginForm())
            {
                if (login.ShowDialog() == DialogResult.OK)
                {
                    Application.Run(new MainForm());
                }
            }
        }
    }
}
