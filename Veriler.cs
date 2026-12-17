using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;

namespace ElektronKitabxanaSistemi
{
    // ===================== MODEL SİNİFLƏRİ =====================

    /// <summary>Kitabxanadaki kitab (üz qabığı və elektron nüsxəsi ilə).</summary>
    public class Kitab
    {
        public int Id { get; set; }
        public string Ad { get; set; }
        public string Muellif { get; set; }
        public string Janr { get; set; }
        public int Il { get; set; }               // nəşr ili
        public int Sehife { get; set; }           // səhifə sayı
        public int Nusxe { get; set; }            // kitabxanadaki ümumi nüsxə sayı
        public string Tesvir { get; set; }
        public string Qablaq { get; set; }        // Data/Qablaqlar qovluğundaki fayl adı (boşdursa avtomatik çəkilir)
        public string Elektron { get; set; }      // Data/Fayllar qovluğundaki elektron nüsxənin fayl adı

        /// <summary>Kitabxana uçot kodu: KTB-0001, KTB-0002 və s.</summary>
        public string Kod
        {
            get { return "KTB-" + Id.ToString("D4"); }
        }

        /// <summary>Hazırda oxucularda olan nüsxələrin sayı.</summary>
        public int Verilmis
        {
            get { return Veriler.AktivVerilisSayi(Id); }
        }

        /// <summary>Rəfdə qalan (mövcud) nüsxələrin sayı.</summary>
        public int Movcud
        {
            get { return Math.Max(0, Nusxe - Verilmis); }
        }

        /// <summary>Kitabın elektron nüsxəsi faylı mövcuddurmu?</summary>
        public bool ElektronVarmi
        {
            get { return Veriler.ElektronFaylVar(this); }
        }

        public string Etiket
        {
            get { return Kod + " — " + Ad + " (" + Muellif + ")"; }
        }
    }

    /// <summary>Kitabxananın qeydiyyatlı oxucusu.</summary>
    public class Oxucu
    {
        public int Id { get; set; }
        public string Ad { get; set; }             // ad və soyad
        public string Telefon { get; set; }
        public string Email { get; set; }
        public string Unvan { get; set; }
        public DateTime Qeydiyyat { get; set; }    // qeydiyyat tarixi
        public string Qeyd { get; set; }

        /// <summary>Oxucu bileti: OX-0001, OX-0002 və s.</summary>
        public string Bilet
        {
            get { return "OX-" + Id.ToString("D4"); }
        }

        public string Etiket
        {
            get { return Bilet + " — " + Ad; }
        }
    }

    /// <summary>Kitab verilişi (qaytarılma vəziyyəti ilə birlikdə).</summary>
    public class Verilis
    {
        public int Id { get; set; }
        public string Nomre { get; set; }          // qəbz nömrəsi: VX-2026-0001
        public int KitabId { get; set; }
        public int OxucuId { get; set; }
        public DateTime VerilisTarixi { get; set; }
        public DateTime QaytarmaTarixi { get; set; }   // qaytarmaq üçün son tarix/vaxt
        public bool Qaytarildi { get; set; }
        public DateTime? Faktiki { get; set; }         // faktiki qaytarılma vaxtı (qaytarılmayıbsa null)
        public string Qeyd { get; set; }

        public const string StatusVerilib = "Verilib";
        public const string StatusQaytarilib = "Qaytarılıb";
        public const string StatusGecikib = "Gecikib";

        /// <summary>Cari vəziyyət: Verilib / Qaytarılıb / Gecikib.</summary>
        public string Status
        {
            get
            {
                if (Qaytarildi) return StatusQaytarilib;
                if (DateTime.Now > QaytarmaTarixi) return StatusGecikib;
                return StatusVerilib;
            }
        }

        /// <summary>Aktiv (hələ qaytarılmamış) veriliş vaxtı keçibmi?</summary>
        public bool Gecikib
        {
            get { return !Qaytarildi && DateTime.Now > QaytarmaTarixi; }
        }

        /// <summary>Gecikmə günlərinin sayı (qaytarılıbsa faktiki tarixə görə, yoxsa bu günə görə).</summary>
        public int GecikmeGun
        {
            get
            {
                DateTime son = Qaytarildi && Faktiki.HasValue ? Faktiki.Value : DateTime.Now;
                if (son.Date > QaytarmaTarixi.Date)
                    return (son.Date - QaytarmaTarixi.Date).Days;
                return 0;
            }
        }

        /// <summary>Qaytarmaya qalan gün sayı (gecikibsə mənfi).</summary>
        public int QalanGun
        {
            get
            {
                if (Qaytarildi) return 0;
                return (QaytarmaTarixi.Date - DateTime.Now.Date).Days;
            }
        }

        public string KitabAd
        {
            get { return Veriler.KitabAd(KitabId); }
        }

        public string OxucuAd
        {
            get { return Veriler.OxucuAd(OxucuId); }
        }

        /// <summary>Statusun izahı (cədvəl və qəbz üçün).</summary>
        public string StatusMetni
        {
            get
            {
                if (Qaytarildi) return "Qaytarılıb";
                if (Gecikib) return "Gecikib (" + GecikmeGun + " gün)";
                int q = QalanGun;
                if (q == 0) return "Bu gün son gündür";
                return "Verilib (" + q + " gün qalıb)";
            }
        }
    }

    // ===================== VERİLƏRLƏ İŞLƏMƏ (Fayl əsaslı baza) =====================

    /// <summary>
    /// Bütün məlumatlar proqramın yanındakı Data qovluğunda sadə mətn fayllarında saxlanılır:
    /// kitablar.txt, oxucular.txt, verilisler.txt. Fayllar UTF-8 kodlaşdırmasında yazılır.
    /// </summary>
    public static class Veriler
    {
        public static List<Kitab> Kitablar { get; private set; } = new List<Kitab>();
        public static List<Oxucu> Oxucular { get; private set; } = new List<Oxucu>();
        public static List<Verilis> Verilisler { get; private set; } = new List<Verilis>();

        public static readonly string[] Janrlar =
        {
            "Bədii ədəbiyyat", "Elmi", "Tarix", "Fəlsəfə", "Uşaq ədəbiyyatı", "Dərslik", "İnformatika", "Poeziya"
        };

        public static readonly string[] StatusFilterleri = { "Hamısı", "Verilmişlər", "Qaytarılanlar", "Gecikənlər" };

        private static readonly char Ayirici = '|';
        private static readonly Encoding Kod = new UTF8Encoding(false);

        public static string DataQovluq
        {
            get { return Path.Combine(AppContext.BaseDirectory, "Data"); }
        }

        public static string QablaqQovluq
        {
            get { return Path.Combine(DataQovluq, "Qablaqlar"); }
        }

        public static string FaylQovluq
        {
            get { return Path.Combine(DataQovluq, "Fayllar"); }
        }

        private static string KitabFayl { get { return Path.Combine(DataQovluq, "kitablar.txt"); } }
        private static string OxucuFayl { get { return Path.Combine(DataQovluq, "oxucular.txt"); } }
        private static string VerilisFayl { get { return Path.Combine(DataQovluq, "verilisler.txt"); } }

        // ---------- Giriş yoxlaması ----------
        public static bool GirisYoxla(string istifadeci, string sifre)
        {
            return istifadeci == "admin" && sifre == "1234";
        }

        // ---------- Köməkçi metodlar ----------
        public static Kitab KitabTap(int id)
        {
            foreach (var k in Kitablar)
                if (k.Id == id) return k;
            return null;
        }

        public static Oxucu OxucuTap(int id)
        {
            foreach (var o in Oxucular)
                if (o.Id == id) return o;
            return null;
        }

        public static Verilis VerilisTap(int id)
        {
            foreach (var v in Verilisler)
                if (v.Id == id) return v;
            return null;
        }

        /// <summary>Kitabın adını qaytarır; tapılmasa "Silinmiş kitab".</summary>
        public static string KitabAd(int id)
        {
            Kitab k = KitabTap(id);
            return k != null ? k.Ad : "Silinmiş kitab";
        }

        public static string KitabMuellif(int id)
        {
            Kitab k = KitabTap(id);
            return k != null ? k.Muellif : "—";
        }

        public static string KitabJanr(int id)
        {
            Kitab k = KitabTap(id);
            return k != null ? k.Janr : "—";
        }

        public static string KitabKod(int id)
        {
            Kitab k = KitabTap(id);
            return k != null ? k.Kod : "—";
        }

        /// <summary>Oxucunun adını qaytarır; tapılmasa "Silinmiş oxucu".</summary>
        public static string OxucuAd(int id)
        {
            Oxucu o = OxucuTap(id);
            return o != null ? o.Ad : "Silinmiş oxucu";
        }

        public static string OxucuBilet(int id)
        {
            Oxucu o = OxucuTap(id);
            return o != null ? o.Bilet : "—";
        }

        public static int YeniKitabId()
        {
            int max = 0;
            foreach (var k in Kitablar)
                if (k.Id > max) max = k.Id;
            return max + 1;
        }

        public static int YeniOxucuId()
        {
            int max = 0;
            foreach (var o in Oxucular)
                if (o.Id > max) max = o.Id;
            return max + 1;
        }

        public static int YeniVerilisId()
        {
            int max = 0;
            foreach (var v in Verilisler)
                if (v.Id > max) max = v.Id;
            return max + 1;
        }

        /// <summary>Bu kitabın hazırda oxucularda olan (qaytarılmamış) nüsxələrinin sayı.</summary>
        public static int AktivVerilisSayi(int kitabId)
        {
            int say = 0;
            foreach (var v in Verilisler)
                if (v.KitabId == kitabId && !v.Qaytarildi) say++;
            return say;
        }

        /// <summary>Bu kitabın ümumi veriliş sayı (tarixçə ilə birlikdə).</summary>
        public static int KitabVerilisSayi(int kitabId)
        {
            int say = 0;
            foreach (var v in Verilisler)
                if (v.KitabId == kitabId) say++;
            return say;
        }

        /// <summary>Bu oxucunun hazırda oxuduğu (qaytarılmamış) kitabların sayı.</summary>
        public static int OxucuAktivSayi(int oxucuId)
        {
            int say = 0;
            foreach (var v in Verilisler)
                if (v.OxucuId == oxucuId && !v.Qaytarildi) say++;
            return say;
        }

        /// <summary>Bu oxucunun ümumi götürdüyü kitab sayı.</summary>
        public static int OxucuVerilisSayi(int oxucuId)
        {
            int say = 0;
            foreach (var v in Verilisler)
                if (v.OxucuId == oxucuId) say++;
            return say;
        }

        /// <summary>Bu kitab barədə hər hansı veriliş qeydi varmı? (silmə qadağası)</summary>
        public static bool KitabVerilisdəVarmi(int kitabId)
        {
            foreach (var v in Verilisler)
                if (v.KitabId == kitabId) return true;
            return false;
        }

        /// <summary>Bu oxucu barədə hər hansı veriliş qeydi varmı? (silmə qadağası)</summary>
        public static bool OxucuVerilisdəVarmi(int oxucuId)
        {
            foreach (var v in Verilisler)
                if (v.OxucuId == oxucuId) return true;
            return false;
        }

        /// <summary>Elektron nüsxə faylının tam yolu (fayl yoxdursa boş sətir).</summary>
        public static string ElektronFaylYolu(Kitab k)
        {
            if (k == null || string.IsNullOrWhiteSpace(k.Elektron)) return "";
            string yol = Path.Combine(FaylQovluq, k.Elektron);
            return File.Exists(yol) ? yol : "";
        }

        public static bool ElektronFaylVar(Kitab k)
        {
            return ElektronFaylYolu(k).Length > 0;
        }

        /// <summary>Qablaq faylının tam yolu (fayl yoxdursa boş sətir).</summary>
        public static string QablaqFaylYolu(Kitab k)
        {
            if (k == null || string.IsNullOrWhiteSpace(k.Qablaq)) return "";
            string yol = Path.Combine(QablaqQovluq, k.Qablaq);
            return File.Exists(yol) ? yol : "";
        }

        /// <summary>Cari il üçün növbəti qəbz nömrəsini verir: VX-2026-0001.</summary>
        public static string NomreYarat()
        {
            string bas = "VX-" + DateTime.Today.Year + "-";
            int max = 0;
            foreach (var v in Verilisler)
            {
                if (string.IsNullOrEmpty(v.Nomre) || !v.Nomre.StartsWith(bas)) continue;
                int nomre;
                if (int.TryParse(v.Nomre.Substring(bas.Length), out nomre) && nomre > max) max = nomre;
            }
            return bas + (max + 1).ToString("D4");
        }

        /// <summary>Status filtrinə uyğunluğu yoxlayır: Hamısı / Verilmişlər / Qaytarılanlar / Gecikənlər.</summary>
        public static bool StatusUygundur(Verilis v, string status)
        {
            if (v == null) return false;
            switch (status)
            {
                case "Verilmişlər": return !v.Qaytarildi && !v.Gecikib;
                case "Qaytarılanlar": return v.Qaytarildi;
                case "Gecikənlər": return v.Gecikib;
                default: return true;
            }
        }

        /// <summary>Verilişi qaytarır: vəziyyəti yeniləyir və fayllara yazır.</summary>
        public static void Qaytar(Verilis v, DateTime? vaxt = null)
        {
            if (v == null || v.Qaytarildi) return;
            v.Qaytarildi = true;
            v.Faktiki = vaxt ?? DateTime.Now;
            SaxlaVerilisler();
        }

        /// <summary>Mətni verilmiş uzunluğa qədər qısaldır (qəbz sətirləri üçün).</summary>
        public static string Kisalt(string s, int uzunluq)
        {
            if (string.IsNullOrEmpty(s)) return "";
            if (s.Length <= uzunluq) return s;
            if (uzunluq <= 1) return s.Substring(0, uzunluq);
            return s.Substring(0, uzunluq - 1) + ".";
        }

        /// <summary>
        /// Kitab veriliş qəbzinin mətn sətirlərini hazırlayır.
        /// Həm ekranda göstərmək, həm çap etmək, həm də fayla yazmaq üçün istifadə olunur.
        /// </summary>
        public static List<string> QebzSetirleri(Verilis v)
        {
            var setirler = new List<string>();
            if (v == null) return setirler;

            string xett = new string('=', 56);
            string xett2 = new string('-', 56);

            setirler.Add("                 ELEKTRON KİTABXANA");
            setirler.Add("               KİTAB VERİLİŞ QƏBZİ");
            setirler.Add(xett);
            setirler.Add(string.Format("{0,-16}{1}", "Qəbz №:", v.Nomre));
            setirler.Add(string.Format("{0,-16}{1}", "Veriliş tarixi:", v.VerilisTarixi.ToString("dd.MM.yyyy HH:mm", CultureInfo.InvariantCulture)));
            setirler.Add(string.Format("{0,-16}{1}", "Oxucu:", Kisalt(v.OxucuAd, 36)));
            setirler.Add(string.Format("{0,-16}{1}", "Bilet №:", OxucuBilet(v.OxucuId)));
            setirler.Add(string.Format("{0,-16}{1}", "Kitab:", Kisalt(v.KitabAd, 36)));
            setirler.Add(string.Format("{0,-16}{1}", "Müəllif:", Kisalt(KitabMuellif(v.KitabId), 36)));
            setirler.Add(string.Format("{0,-16}{1}", "Janr:", Kisalt(KitabJanr(v.KitabId), 36)));
            setirler.Add(xett2);
            setirler.Add(string.Format("{0,-16}{1}", "Qaytarma tarixi:", Theme.QisaTarix(v.QaytarmaTarixi) + " (saat 18:00-dək)"));
            setirler.Add(string.Format("{0,-16}{1}", "Status:", v.StatusMetni));
            if (v.Qaytarildi && v.Faktiki.HasValue)
                setirler.Add(string.Format("{0,-16}{1}", "Qaytarılıb:", v.Faktiki.Value.ToString("dd.MM.yyyy HH:mm", CultureInfo.InvariantCulture) +
                    (v.GecikmeGun > 0 ? "  (" + v.GecikmeGun + " gün gecikmə ilə)" : "")));
            if (!string.IsNullOrWhiteSpace(v.Qeyd))
                setirler.Add(string.Format("{0,-16}{1}", "Qeyd:", Kisalt(v.Qeyd, 36)));
            setirler.Add(xett2);
            setirler.Add("Qaydalar:");
            setirler.Add(" 1. Kitab qaytarma tarixinə qədər kitabxanaya qaytarılmalıdır.");
            setirler.Add(" 2. Kitabın bütövlüyünə oxucu məsuliyyət daşıyır.");
            setirler.Add(" 3. Qəbz itdikdə oxucu şəxsiyyət vəsiqəsini təqdim edir.");
            setirler.Add(xett);
            setirler.Add("");
            setirler.Add("  Təhvil verdi : __________________   Qəbul etdi : __________________");
            setirler.Add("");
            setirler.Add("                Elektron Kitabxana Sistemi");
            return setirler;
        }

        // ---------- Bütün veriləri yükləmə / saxlama ----------
        public static void Yukle()
        {
            Directory.CreateDirectory(DataQovluq);
            Directory.CreateDirectory(QablaqQovluq);
            Directory.CreateDirectory(FaylQovluq);

            if (!File.Exists(KitabFayl) || !File.Exists(OxucuFayl) || !File.Exists(VerilisFayl))
            {
                NumuneVerilerYarat();
                Saxla();
                return;
            }

            Kitablar = KitablariOxu();
            Oxucular = OxuculariOxu();
            Verilisler = VerilisleriOxu();
        }

        public static void Saxla()
        {
            SaxlaKitablar();
            SaxlaOxucular();
            SaxlaVerilisler();
        }

        public static void SaxlaKitablar()
        {
            Directory.CreateDirectory(DataQovluq);
            var setirler = new List<string>();
            foreach (var k in Kitablar)
            {
                setirler.Add(string.Join(Ayirici.ToString(), new string[]
                {
                    k.Id.ToString(),
                    Temizle(k.Ad),
                    Temizle(k.Muellif),
                    Temizle(k.Janr),
                    k.Il.ToString(),
                    k.Sehife.ToString(),
                    k.Nusxe.ToString(),
                    Temizle(k.Tesvir),
                    Temizle(k.Qablaq),
                    Temizle(k.Elektron)
                }));
            }
            File.WriteAllLines(KitabFayl, setirler, Kod);
        }

        public static void SaxlaOxucular()
        {
            Directory.CreateDirectory(DataQovluq);
            var setirler = new List<string>();
            foreach (var o in Oxucular)
            {
                setirler.Add(string.Join(Ayirici.ToString(), new string[]
                {
                    o.Id.ToString(),
                    Temizle(o.Ad),
                    Temizle(o.Telefon),
                    Temizle(o.Email),
                    Temizle(o.Unvan),
                    o.Qeydiyyat.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                    Temizle(o.Qeyd)
                }));
            }
            File.WriteAllLines(OxucuFayl, setirler, Kod);
        }

        public static void SaxlaVerilisler()
        {
            Directory.CreateDirectory(DataQovluq);
            var setirler = new List<string>();
            foreach (var v in Verilisler)
            {
                setirler.Add(string.Join(Ayirici.ToString(), new string[]
                {
                    v.Id.ToString(),
                    Temizle(v.Nomre),
                    v.KitabId.ToString(),
                    v.OxucuId.ToString(),
                    v.VerilisTarixi.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture),
                    v.QaytarmaTarixi.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture),
                    v.Qaytarildi ? "1" : "0",
                    v.Faktiki.HasValue ? v.Faktiki.Value.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture) : "",
                    Temizle(v.Qeyd)
                }));
            }
            File.WriteAllLines(VerilisFayl, setirler, Kod);
        }

        // ---------- Faylları oxuma ----------
        private static List<Kitab> KitablariOxu()
        {
            var siyahi = new List<Kitab>();
            if (!File.Exists(KitabFayl)) return siyahi;

            foreach (string setir in File.ReadAllLines(KitabFayl, Kod))
            {
                if (string.IsNullOrWhiteSpace(setir)) continue;
                string[] p = setir.Split(Ayirici);
                if (p.Length < 10) continue;
                try
                {
                    siyahi.Add(new Kitab
                    {
                        Id = int.Parse(p[0]),
                        Ad = p[1],
                        Muellif = p[2],
                        Janr = p[3],
                        Il = int.Parse(p[4]),
                        Sehife = int.Parse(p[5]),
                        Nusxe = int.Parse(p[6]),
                        Tesvir = p[7],
                        Qablaq = p[8],
                        Elektron = p[9]
                    });
                }
                catch
                {
                    // zədələnmiş sətri ötürürük
                }
            }
            return siyahi;
        }

        private static List<Oxucu> OxuculariOxu()
        {
            var siyahi = new List<Oxucu>();
            if (!File.Exists(OxucuFayl)) return siyahi;

            foreach (string setir in File.ReadAllLines(OxucuFayl, Kod))
            {
                if (string.IsNullOrWhiteSpace(setir)) continue;
                string[] p = setir.Split(Ayirici);
                if (p.Length < 7) continue;
                try
                {
                    DateTime qeydiyyat;
                    if (!DateTime.TryParseExact(p[5], "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out qeydiyyat))
                        qeydiyyat = DateTime.Today;

                    siyahi.Add(new Oxucu
                    {
                        Id = int.Parse(p[0]),
                        Ad = p[1],
                        Telefon = p[2],
                        Email = p[3],
                        Unvan = p[4],
                        Qeydiyyat = qeydiyyat,
                        Qeyd = p[6]
                    });
                }
                catch { }
            }
            return siyahi;
        }

        private static List<Verilis> VerilisleriOxu()
        {
            var siyahi = new List<Verilis>();
            if (!File.Exists(VerilisFayl)) return siyahi;

            foreach (string setir in File.ReadAllLines(VerilisFayl, Kod))
            {
                if (string.IsNullOrWhiteSpace(setir)) continue;
                string[] p = setir.Split(Ayirici);
                if (p.Length < 9) continue;
                try
                {
                    DateTime verilis, qaytarma;
                    DateTime.TryParseExact(p[4], "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out verilis);
                    DateTime.TryParseExact(p[5], "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out qaytarma);

                    DateTime? faktiki = null;
                    DateTime f;
                    if (!string.IsNullOrWhiteSpace(p[7]) &&
                        DateTime.TryParseExact(p[7], "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out f))
                        faktiki = f;

                    siyahi.Add(new Verilis
                    {
                        Id = int.Parse(p[0]),
                        Nomre = p[1],
                        KitabId = int.Parse(p[2]),
                        OxucuId = int.Parse(p[3]),
                        VerilisTarixi = verilis,
                        QaytarmaTarixi = qaytarma,
                        Qaytarildi = p[6] == "1",
                        Faktiki = faktiki,
                        Qeyd = p[8]
                    });
                }
                catch { }
            }
            return siyahi;
        }

        /// <summary>Mətnin içindəki ayırıcı və sətir keçidini təmizləyir.</summary>
        private static string Temizle(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            return s.Replace('|', '/').Replace("\r", " ").Replace("\n", " ").Trim();
        }

        // ---------- Yedəkləmə: bütün Data qovluğunun surəti ----------
        public static string YedekAl(string hedefQovluq)
        {
            if (string.IsNullOrWhiteSpace(hedefQovluq)) return "";
            Saxla();   // aktual məlumatlar əvvəlcə fayllara yazılsın

            string ad = "KitabxanaYedek_" + DateTime.Now.ToString("yyyyMMdd_HHmmss", CultureInfo.InvariantCulture);
            string hedef = Path.Combine(hedefQovluq, ad);
            Directory.CreateDirectory(hedef);

            foreach (string fayl in Directory.GetFiles(DataQovluq, "*.txt"))
            {
                File.Copy(fayl, Path.Combine(hedef, Path.GetFileName(fayl)), true);
            }

            QovluqSurati(QablaqQovluq, Path.Combine(hedef, "Qablaqlar"));
            QovluqSurati(FaylQovluq, Path.Combine(hedef, "Fayllar"));
            return hedef;
        }

        private static void QovluqSurati(string qaynaq, string hedef)
        {
            if (!Directory.Exists(qaynaq)) return;
            Directory.CreateDirectory(hedef);
            foreach (string fayl in Directory.GetFiles(qaynaq))
            {
                try { File.Copy(fayl, Path.Combine(hedef, Path.GetFileName(fayl)), true); }
                catch { /* fayl açıqdırsa ötürülür */ }
            }
        }

        // ---------- İlk işə salma üçün nümunə məlumatlar ----------
        private static void NumuneVerilerYarat()
        {
            Directory.CreateDirectory(FaylQovluq);

            // Nümunə elektron nüsxələr (real layihədə burada PDF/EPUB/TXT faylları olur)
            FaylYaz("numune_oluler.txt", "ÖLÜLƏR — NÜMUNƏ ELEKTRON NÜSXƏ",
                "Bu fayl Elektron Kitabxana Sistemi tərəfindən ilk işə salınma zamanı yaradılan nümunə elektron nüsxədir.",
                "Real layihədə kitabın elektron versiyası (PDF, EPUB və ya TXT formatında) bu qovluğa yerləşdirilir",
                "və «Kitablar» bölməsində «E-kitab» düyməsi ilə kitaba bağlanır. Sonra «Aç» düyməsi faylı sistemin",
                "standart oxuyucusunda açar.");
            FaylYaz("numune_alqoritm.txt", "ALQORİTMLƏRƏ GİRİŞ — NÜMUNƏ ELEKTRON NÜSXƏ",
                "Alqoritm — verilmiş məsələnin həlli üçün ardıcıl əmrlər toplusudur.",
                "Bu nümunə fayl elektron nüsxə funksiyasını yoxlamaq üçün nəzərdə tutulub.",
                "Faylı redaktə edib öz qeydlərinizi əlavə edə bilərsiniz.");
            FaylYaz("numune_proqram.txt", "C# PROQRAMLAŞDIRMA ƏSASLARI — NÜMUNƏ ELEKTRON NÜSXƏ",
                "Proqramlaşdırma dili — kompüterə əmrləri çatdırmaq üçün rəsmi sintaksisə malik vasitədir.",
                "C# dili .NET platformasında tətbiqlər hazırlamaq üçün geniş istifadə olunur.",
                "Windows Forms kitabxanası ilə masaüstü proqramlar yaratmaq mümkündür.");

            Kitablar = new List<Kitab>
            {
                new Kitab { Id = 1, Ad = "Ölülər", Muellif = "Cəlil Məmmədquluzadə", Janr = "Bədii ədəbiyyat", Il = 1909, Sehife = 208, Nusxe = 4, Tesvir = "Azərbaycan satirasının klassik nümunəsi.", Qablaq = "", Elektron = "numune_oluler.txt" },
                new Kitab { Id = 2, Ad = "Kiçik prins", Muellif = "Antuan de Sent-Ekzüperi", Janr = "Uşaq ədəbiyyatı", Il = 1943, Sehife = 96, Nusxe = 5, Tesvir = "Böyüklər üçün də fəlsəfi nağıl.", Qablaq = "", Elektron = "" },
                new Kitab { Id = 3, Ad = "Seçilmiş şerlər", Muellif = "Səməd Vurğun", Janr = "Poeziya", Il = 1956, Sehife = 312, Nusxe = 3, Tesvir = "Vətən və məhəbbət mövzusunda şerlər.", Qablaq = "", Elektron = "" },
                new Kitab { Id = 4, Ad = "Kitabi-Dədə Qorqud", Muellif = "Anonim", Janr = "Tarix", Il = 2018, Sehife = 240, Nusxe = 2, Tesvir = "Oğuz dastanlarının toplusu.", Qablaq = "", Elektron = "" },
                new Kitab { Id = 5, Ad = "Fəlsəfəyə giriş", Muellif = "Əli Quliyev", Janr = "Fəlsəfə", Il = 2016, Sehife = 356, Nusxe = 3, Tesvir = "Fəlsəfi təlimlərə qısa baxış.", Qablaq = "", Elektron = "" },
                new Kitab { Id = 6, Ad = "Riyazi analizin əsasları", Muellif = "Məmməd İsmayılov", Janr = "Dərslik", Il = 2019, Sehife = 420, Nusxe = 6, Tesvir = "Ali məktəblər üçün dərs vəsaiti.", Qablaq = "", Elektron = "" },
                new Kitab { Id = 7, Ad = "Alqoritmlərə giriş", Muellif = "Elçin Məmmədov", Janr = "İnformatika", Il = 2021, Sehife = 388, Nusxe = 4, Tesvir = "Məlumat strukturları və alqoritmlər.", Qablaq = "", Elektron = "numune_alqoritm.txt" },
                new Kitab { Id = 8, Ad = "C# proqramlaşdırma əsasları", Muellif = "Rəşad Əliyev", Janr = "İnformatika", Il = 2022, Sehife = 512, Nusxe = 5, Tesvir = "Obyekt-yönümlü proqramlaşdırma praktikumu.", Qablaq = "", Elektron = "numune_proqram.txt" },
                new Kitab { Id = 9, Ad = "Qarabağ: tarix və memarlıq", Muellif = "Elmar Hacıyev", Janr = "Tarix", Il = 2015, Sehife = 276, Nusxe = 2, Tesvir = "Bölgənin tarixi abidələri.", Qablaq = "", Elektron = "" },
                new Kitab { Id = 10, Ad = "Kainatın qısa tarixi", Muellif = "Stiven Hokinq", Janr = "Elmi", Il = 1988, Sehife = 256, Nusxe = 3, Tesvir = "Kosmologiya və zaman haqqında.", Qablaq = "", Elektron = "" },
                new Kitab { Id = 11, Ad = "Psixologiyanın əsasları", Muellif = "Ülkər Əliyeva", Janr = "Elmi", Il = 2018, Sehife = 300, Nusxe = 3, Tesvir = "Şəxsiyyət və davranış psixologiyası.", Qablaq = "", Elektron = "" },
                new Kitab { Id = 12, Ad = "Xəmsə", Muellif = "Nizami Gəncəvi", Janr = "Poeziya", Il = 2012, Sehife = 640, Nusxe = 2, Tesvir = "Beş poemadan ibarət klassik toplu.", Qablaq = "", Elektron = "" }
            };

            Oxucular = new List<Oxucu>
            {
                new Oxucu { Id = 1, Ad = "Aysel Məmmədova", Telefon = "+994 50 123 45 67", Email = "aysel.m@mail.az", Unvan = "Bakı, Nərimanov r., Təbriz küç. 14", Qeydiyyat = DateTime.Today.AddDays(-210), Qeyd = "" },
                new Oxucu { Id = 2, Ad = "Elvin Quliyev", Telefon = "+994 55 234 56 78", Email = "elvin.q@mail.az", Unvan = "Bakı, Yasamal r., H.Zərdabi pr. 32", Qeydiyyat = DateTime.Today.AddDays(-180), Qeyd = "" },
                new Oxucu { Id = 3, Ad = "Nərmin Həsənova", Telefon = "+994 70 345 67 89", Email = "nermin.h@mail.az", Unvan = "Sumqayıt, 12-ci məhəllə, ev 5", Qeydiyyat = DateTime.Today.AddDays(-150), Qeyd = "" },
                new Oxucu { Id = 4, Ad = "Tural Əliyev", Telefon = "+994 51 456 78 90", Email = "tural.a@mail.az", Unvan = "Gəncə, Kəpəz r., Nizami küç. 22", Qeydiyyat = DateTime.Today.AddDays(-120), Qeyd = "" },
                new Oxucu { Id = 5, Ad = "Leyla İsmayılova", Telefon = "+994 77 567 89 01", Email = "leyla.i@mail.az", Unvan = "Bakı, Xətai r., 28 May küç. 7", Qeydiyyat = DateTime.Today.AddDays(-95), Qeyd = "" },
                new Oxucu { Id = 6, Ad = "Rəşad Süleymanov", Telefon = "+994 50 678 90 12", Email = "reshad.s@mail.az", Unvan = "Bakı, Səbail r., Neftçilər pr. 61", Qeydiyyat = DateTime.Today.AddDays(-60), Qeyd = "" },
                new Oxucu { Id = 7, Ad = "Günel Abbasova", Telefon = "+994 55 789 01 23", Email = "gunel.a@mail.az", Unvan = "Şəki, M.F.Axundzadə küç. 9", Qeydiyyat = DateTime.Today.AddDays(-30), Qeyd = "" },
                new Oxucu { Id = 8, Ad = "Kamran Cəfərov", Telefon = "+994 70 890 12 34", Email = "kamran.c@mail.az", Unvan = "Lənkəran, S.Vurğun küç. 40", Qeydiyyat = DateTime.Today.AddDays(-12), Qeyd = "" }
            };

            DateTime bugun = DateTime.Today;
            int il = bugun.Year;
            string vx = "VX-" + il + "-";

            // Qısa köməkçi: veriliş qeydi yaradır (veriliş tarixi həmişə 11:20, qaytarma həddi 18:00)
            Func<int, int, int, int, string, int, bool, int, string, Verilis> yeni =
                (id, kitabId, oxucuId, verilisGun, qeyd, faktikiGun, qaytarildi, faktikiSaat, qeydMetni) =>
                {
                    DateTime verilis = bugun.AddDays(verilisGun).AddHours(11).AddMinutes(20);
                    DateTime qaytarma = verilis.Date.AddDays(14).AddHours(18);
                    return new Verilis
                    {
                        Id = id,
                        Nomre = vx + id.ToString("D4"),
                        KitabId = kitabId,
                        OxucuId = oxucuId,
                        VerilisTarixi = verilis,
                        QaytarmaTarixi = qaytarma,
                        Qaytarildi = qaytarildi,
                        Faktiki = qaytarildi ? bugun.AddDays(faktikiGun).AddHours(faktikiSaat).AddMinutes(15) : (DateTime?)null,
                        Qeyd = qeydMetni ?? ""
                    };
                };

            Verilisler = new List<Verilis>
            {
                // Tarixçə (qaytarılmış köhnə verilişlər)
                yeni(12, 2, 1, -44, "", -32, true, 14, ""),
                yeni(13, 1, 3, -40, "", -27, true, 16, ""),
                yeni(14, 7, 5, -37, "", -24, true, 11, ""),
                yeni(15, 4, 2, -34, "", -21, true, 17, ""),
                yeni(16, 2, 6, -31, "", -18, true, 10, ""),
                yeni(17, 12, 8, -28, "", -15, true, 15, ""),
                // Son 24 günün verilişləri
                yeni(1, 1, 1, -24, "", -11, true, 15, ""),
                yeni(2, 7, 2, -22, "", -8, true, 16, ""),
                yeni(3, 3, 3, -19, "", -7, true, 12, "Vaxtından əvvəl qaytarıldı"),
                yeni(4, 11, 7, -18, "", 0, false, 0, ""),                 // gecikib (4 gün)
                yeni(5, 10, 4, -17, "", -3, true, 17, ""),
                yeni(6, 5, 5, -15, "", 0, false, 0, ""),                  // gecikib (1 gün)
                yeni(7, 4, 6, -13, "Tələbə layihəsi üçün", 0, false, 0, ""),
                yeni(8, 12, 1, -10, "", 0, false, 0, ""),
                yeni(9, 6, 8, -8, "", 0, false, 0, ""),
                yeni(10, 8, 2, -6, "", 0, false, 0, ""),
                yeni(11, 2, 3, -5, "", 0, false, 0, "")
            };
            // Tarixçədə gecikməli qaytarılma nümunəsi: 13 nömrəli verilişin faktiki tarixini bir gün gecikdiririk
            var gecikmisNümunə = VerilisTap(13);
            if (gecikmisNümunə != null && gecikmisNümunə.Faktiki.HasValue)
                gecikmisNümunə.Faktiki = gecikmisNümunə.QaytarmaTarixi.AddDays(1);

            // Tarixçə nömrələrini ardıcıl edirik (1..17)
            Verilisler = Verilisler.OrderBy(v => v.VerilisTarixi).ToList();
            for (int i = 0; i < Verilisler.Count; i++)
            {
                Verilisler[i].Id = i + 1;
                Verilisler[i].Nomre = vx + (i + 1).ToString("D4");
            }
        }

        private static void FaylYaz(string ad, string basliq, params string[] abzaslar)
        {
            try
            {
                var sb = new StringBuilder();
                sb.AppendLine(basliq);
                sb.AppendLine(new string('=', basliq.Length));
                sb.AppendLine();
                foreach (string abzas in abzaslar)
                {
                    sb.AppendLine(abzas);
                    sb.AppendLine();
                }
                sb.AppendLine("— Elektron Kitabxana Sistemi");
                File.WriteAllText(Path.Combine(FaylQovluq, ad), sb.ToString(), Kod);
            }
            catch { /* nümunə fayl yazılmazsa proqram yenə işləyir */ }
        }
    }
}
