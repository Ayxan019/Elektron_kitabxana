# 📚 Elektron Kitabxana Sistemi (C# Windows Forms)

**Fənn:** Müasir proqramlaşdırma dilləri I (KOMP 359) — sərbəst iş / kurs layihəsi  
**Texnologiya:** C#, .NET 8, Windows Forms, Visual Studio 2022  
**Dizayn:** **"Emerald Shelf" (Zümrüd Rəf)** — Apple Books, Kindle və müasir kitabxana estetikasından ilhamlanan, əvvəlki layihələrdən (butik/sidebar, sadə tibb paneli və "Cinema Dark") **tamamilə fərqli** açıq temalı görkəm: perqament çalarlı isti fon (`#F6F2E9`), ağ yumru künclü kartlar, tünd meşə/zümrüd yaşılı üst zolaq (`#0E3B2E` → `#12805C`), zümrüd (`#12805C`) və tunc-qızılı (`#C8912E`, `#E0B04A`) vurğular. Solda yan panel **yoxdur** — naviqasiya yuxarıda üzən "həb" düymələridir. Başlıqda tünd yaşıl afişa (hero) kartı və GDI+ ilə proqramla çəkilən 3D kitab qablaqları, paneldə "Rəfdə yenilər" kitab rəfi, formalarda prosedur qablaq önizləməsi var.  
**Şriftlər:** Başlıqlar — **Palatino Linotype** (serif), əsas mətn — **Segoe UI**, qəbz və çap sənədləri — **Consolas** (monoaralı).  
**Demo giriş:** istifadəçi adı `admin` / şifrə `1234`

> **Digər layihələrdən əsas fərqlər:** Satış/butik layihəsindəki krem-bənövşəyi "Georgia" üslubu, Xəstəxana layihəsindəki sadə firuzəyi panel və Anbar layihəsindəki qara "Cinema Dark" (sol sidebar + neon hero) burada təkrarlanmır. Bu sistemdə **yan panel yoxdur**, naviqasiya üstdə tünd yaşıl zolaqdadır, fon açıq perqamentdir, vurğular zümrüd + qızılıdır, başlıqlar serif (Palatino) şriftlədir və bütün kitab qablaqları proqramın özü tərəfindən çəkilir.

---

## 1. Layihəni necə işə salmaq olar?

1. `ElektronKitabxanaSistemi.sln` faylını Visual Studio 2022 ilə açın.
2. `ElektronKitabxanaSistemi` layihəsinə sağ klik → **Set as Startup Project** (lazımdırsa).
3. **F5** (və ya yaşıl ▶ "Start") düyməsini basın.
4. Giriş ekranında `admin` / `1234` yazıb **DAXİL OL** düyməsini basın (və ya aşağıdakı **"Demo giriş: admin / 1234 · kliklə doldur"** zolağına klikləyin — sahələr avtomatik dolur).
5. Qısa yüklənmə ekranından (Splash) sonra idarəetmə paneli açılır.

> Alternativ: `ElektronKitabxanaSistemi` qovluğunda terminal açıb `dotnet run` yazmaq kifayətdir (.NET 8 SDK tələb olunur).
> İlk işə salındıqda proqramın yanında `Data` qovluğu və nümunə məlumatlar (**12 kitab, 8 oxucu, 17 veriliş**, 3 nümunə elektron nüsxə) avtomatik yaradılır.

### Kodu Visual Studio-da necə görmək olar?

Visual Studio forma faylına iki dəfə kliklədikdə **dizayneri** (düymələrin şəklini) açır, kodu yox. Kodu görmək üçün:

1. Sağ tərəfdəki **Solution Explorer** pəncərəsində `ElektronKitabxanaSistemi` layihəsinin yanındakı kiçik oxu (▸) basıb açın — bütün `.cs` faylları orada görünəcək.
2. `MainForm.cs`, `Veriler.cs`, `Theme.cs` və s. fayla **iki dəfə klik** edin (dizayneri olmayan fayllar birbaşa kod kimi açılır).
3. Formanın kodunu görmək üçün: `KitablarForm.cs` üzərinə **sağ klik → View Code** (və ya faylı seçib **F7**).
4. Dizaynerlə kod arasında keçid: dizayner açıqkən **F7** kodu, kod açıqkən **Shift+F7** dizayneri açır.
5. Əgər Solution Explorer görünmürsə: yuxarı menyudan **View → Solution Explorer** (Ctrl+Alt+L).
6. Hər formanın dizayn hissəsi ayrıca `*.Designer.cs` faylındadır (məs. `LoginForm.Designer.cs`) — onu da eyni qaydada aça bilərsiniz.
7. Yeni fayllar görünmürsə, həlli (`ElektronKitabxanaSistemi.sln`) bağlayıb yenidən açın.

---

## 2. Proqramın imkanları

| Bölmə | Nə edir |
|---|---|
| **Giriş ekranı (`LoginForm`)** | Çərçivəsiz, yumru künclü pəncərə (880×580, sürükləyə bilərsiniz). Perqament fon və incə dekorativ əyrilər (`LoginForm_Paint`), üzərində üzən ağ **"oxucu bileti" kartı**. **Sol tünd yaşıl brend paneli (286 px):** medalyon loqo, "RƏQƏMSAL KİTABXANA" qızılı yazısı, Palatino serif "Elektron Kitabxana" başlığı, "Hər kitab yeni bir qapıdır." şüarı və GDI+ ilə çəkilən qızılı-yaşıl **kitab rəfi illüstrasiyası**. **Sağ hissə:** "Xoş gəlmisiniz" serif başlığı, ikonlu və yumru künclü istifadəçi adı/şifrə sahələri (fokusda zümrüd, xəta zamanı qırmızı haşiyə), **"Şifrəni göstər"** CheckBox-ı, xəta mesajı, zümrüd **DAXİL OL** düyməsi və kliklə doldurulan demo çipi. Esc ilə bağlanma, səhv girişdə `SystemSounds.Hand`, `ErrorProvider` ilə validasiya |
| **Yüklənmə ekranı (`SplashForm`)** | Yığcam, yumru künclü pəncərə (440×330): perqament fon, loqo, Palatino serif "Elektron Kitabxana" başlığı, zümrüd rəngli **əl ilə çəkilmiş progress zolağı** (`pnlProgress_Paint`), faiz göstəricisi və **Timer** vasitəsilə dəyişən status mətnləri (kataloq, oxucular, veriliş jurnalı hazırlanır…) |
| **İdarəetmə paneli (`MainForm`)** | Çərçivəsiz, yumru künclü pəncərə (1280×800). **Yuxarı tünd meşə yaşılı üst zolaq (84 px):** loqo + "Elektron Kitabxana / RƏQƏMSAL KİTABXANA", üzən "həb" formalı ikonlu naviqasiya düymələri (**İdarə paneli, Kitablar, Oxucular, Verilişlər, Hesabatlar, Haqqında** — aktiv bölmə açıq zümrüd həbdə, ağ mətn), sağda avatar dairəsi ("A"), "Admin / Kitabxanaçı" və ikonlu **Çıxış** düyməsi (təsdiq soruşur). Altında səhifə başlığı və canlı saat/tarix (azərbaycanca, Timer). **Afişa (hero) kartı:** tünd yaşıl gradient, "Kitabxananız rəqəmsal rəfdə." serif başlığı, "Kataloqa bax" (qızılı) və "Kitab ver" düymələri, sağda əyilmiş vəziyyətdə **3D prosedur kitab qablaqları** (`pnlHero_Paint`). **4 göstərici kartı** (KİTAB NÖVLƏRİ, OXUCULAR, VERİLMİŞ KİTABLAR, GECİKƏN KİTABLAR — rəngli ikon dairəsi ilə, klikləməklə uyğun bölmə açılır; gecikənlər kartı açanda jurnal "Gecikənlər" süzgəci ilə açılır). Aşağıda **"Rəfdə yenilər"** (ən çox oxunan 5 kitab rəf kimi çəkilir, üzərinə gələndə qalxır, kliklə axtarışla Kitablar səhifəsi açılır), **"Qaytarılmalı olanlar"** (qaytarma tarixi ən yaxın olan aktiv verilişlər, "Gecikib · N gün" qırmızı / "N gün qalıb" yaşıl çiplərlə), **"Son verilişlər"** (son 4 veriliş, status çipləri ilə) və **"Sürətli əmrlər"** (Kitab ver, Oxucu əlavə et, Hesabatlar, Yedək al, Yenilə) kartları |
| **Alt pəncərələrin ümumi görkəmi** | Bütün alt pəncərələr (`KitablarForm`, `OxucularForm`, `VerilislerForm`, `HesabatlarForm`, `HaqqindaForm`, `QebzForm`) **çərçivəsiz**, yumru künclü pəncərələrdir: yuxarıda **ağ başlıq zolağı** (Palatino serif başlıq, boz alt yazı, sağda boz `✕` bağlama düyməsi — üzərinə gələndə açıq qırmızı fon), başlıqdan sıxaraq pəncərəni sürükləmə (`Theme.PencereSurukle`), Esc ilə bağlanma, perqament fonda ağ yumru künclü kart panelləri (`Theme.KartCerceve`), pastel yumşaq düymələr (əsas əmrlər zümrüd, köməkçilər mavi/qızılı/boz). Bütün cədvəllər `Theme.GridStill` ilə "kitab rəfi" stilindədir (açıq yaşıl başlıq, seçilmiş sətir açıq zümrüd), boş nəticədə cədvəlin ortasında izahlı mesaj (`Theme.BosCedvelMesaji`) göstərilir |
| **Kitablar (`KitablarForm`)** | 1180×740. **Sol kart — forma:** prosedur qablaq önizləməsi (janra uyğun rəngli cild, kitabın adı və müəllifi ilə; istəsəniz **"Qablaq seç"** ilə öz şəklinizi PNG/JPG, maks. 2 MB yükləyə bilərsiniz → `Data\Qablaqlar`), "Qablaqı sil", **Kitabın adı\***, **Müəllif\***, **Janr\*** (8 janr), Nəşr ili, Səhifə sayı, Nüsxə sayı, Qısa təsvir, **Elektron nüsxə** ("Fayl seç" → `Data\Fayllar`, maks. 25 MB; **"Aç"** faylı sistemin standart proqramında açır; "Faylı sil"), düymələr: **Əlavə et, Yenilə, Sil, Təmizlə**. **Sağ kart — kataloq:** ikonlu ani axtarış (ad, müəllif, kod, janr, il), janr süzgəci, **"Yalnız mövcud olanlar"**, "Sıfırla", say göstəricisi ("Cəmi 12 kitab · 42 nüsxə, 35 rəfdə"), cədvəl: Kod, Ad, Müəllif, Janr, İl, Səh., Nüsxə, Mövcud, E-kitab. Kitab kodu avtomatik `KTB-0001` formatındadır. Eyni ad + müəlliflə ikinci kitab qadağandır; nüsxə sayı oxuculardakı aktiv nüsxələrdən az edilə bilməz; **veriliş tarixçəsi olan kitab silinmir** (tarixçəsiz kitab təsdiqlə silinir, onun qablaq/e-kitab faylları da silinir) |
| **Oxucular (`OxucularForm`)** | 1080×700. **Sol kart — forma:** Ad və soyad\*, Telefon\*, E-poçt, Ünvan, Qeydiyyat tarixi (`DateTimePicker`, gələcək tarix seçilə bilməz), Qeyd, izahedici məlumat qutusu; düymələr: **Əlavə et, Yenilə, Sil, Təmizlə**. Oxucu bileti avtomatik `OX-0001` formatındadır. **Sağ kart — siyahı:** ikonlu axtarış (ad, bilet, telefon, e-poçt, ünvan), "Sıfırla", say göstəricisi ("Cəmi 8 oxucu · Aktiv oxucu: 7"), cədvəl: Bilet, Ad və soyad, Telefon, E-poçt, Qeydiyyat, Aktiv kitab, Cəmi veriliş. Eyni ad + telefonla təkrar qeydiyyat qadağandır; **veriliş tarixçəsi olan oxucu silinmir** |
| **Verilişlər (`VerilislerForm`)** | 1220×740. **Sol kart — "Kitab verilişi":** Oxucu (ComboBox), Kitab (yalnız rəfdə nüsxəsi olanlar), seçilmiş kitab haqqında məlumat qutusu (müəllif, janr, "Rəfdə: 4 / 4"), Veriliş tarixi, Müddət (gün, standart 14), avtomatik hesablanan **qaytarma tarixi** ("31.12.2026 · saat 18:00"; vaxt keçibsə qırmızı xəbərdarlıq), Qeyd, zümrüd **"Kitabı ver"** düyməsi, növbəti qəbz nömrəsi (`VX-YYYY-0018`) və izahedici qutu. **Sağ kart — veriliş jurnalı:** ikonlu axtarış (qəbz №, oxucu, bilet, kitab, kod), status süzgəci (Hamısı / Verilmişlər / Qaytarılanlar / Gecikənlər), "Sıfırla", xülasə ("Cəmi 17 veriliş · Verilib: 5 · Gecikib: 2 · Qaytarılıb: 10"), cədvəl: Qəbz №, Oxucu, Kitab, Verilib, Qaytarma, Status (rəngli: yaşıl qaytarılıb, qırmızı gecikib, mavi verilib), aşağıda **"Qəbz / çap"** və **"Qaytar"** düymələri. Sətirə iki dəfə klikləmək qəbzi açır. **Qaydalar:** eyni oxucuya eyni kitabın ikinci aktiv nüsxəsi verilmir; bir oxucuda eyni vaxtda **ən çox 5 aktiv kitab** ola bilər; kitab veriləndə nüsxə sayı azalır, qəbz pəncərəsi avtomatik açılır; **"Qaytar"** təsdiqdən sonra faktiki tarixi yazır, kitabı rəfə qaytarır və statusu "Qaytarılıb" edir. Qaytarma tarixi keçən verilişlər avtomatik **"Gecikib"** statusu alır. Veriliş tarixi geriyə (keçmiş tarixə) seçilibsə, gecikmiş veriliş yaranacağı üçün əlavə təsdiq soruşulur |
| **Qəbz (`QebzForm`)** | 560×640, modal pəncərə: `RichTextBox` (Consolas) içində formatlanmış **"KİTAB VERİLİŞ QƏBZİ"** — qəbz №, veriliş tarixi, oxucu və bilet №, kitab, müəllif, janr, qaytarma tarixi (saat 18:00-dək), status, qeydlər, 3 qayda, "Təhvil verdi / Qəbul etdi" imza xətləri. Düymələr: **"Çap et"** (`PrintDocument` + `PrintPreviewDialog`), **"TXT kimi saxla"** (`SaveFileDialog`, UTF-8), **"Bağla"**. Parametrsiz konstruktor ən son verilişin qəbzini göstərir |
| **Hesabatlar (`HesabatlarForm`)** | 1220×800. **Süzgəc kartı:** Başlanğıc tarix / Son tarix (`DateTimePicker`, standart — son 60 gün; əks tarix seçiləndə avtomatik düzəldilir), Status (4 seçim), Janr (8 janr + "Bütün janrlar"), **"TXT kimi saxla"**, **"Çap et"**, "Sıfırla". **4 statistika kartı:** Veriliş sayı, Qaytarılan (faizlə), Aktiv (oxucularda), Gecikən (qırmızı). **"Janrlar üzrə verilişlər"** — GDI+ ilə çəkilən sütun diaqramı (hər janr öz rəng cütündə, şkala xətləri, dəyər etiketləri). **"Ən çox verilən 5 kitab"** və **"Ən aktiv 5 oxucu"** — üfüqi zolaqlı reytinq diaqramları. **"Verilişlər cədvəli"** — süzgəcə uyğun verilişlər (rəngli status, üzərinə gələndə ətraflı ipucu). Nəticə yoxdursa, diaqramlarda və cədvəldə "uyğun veriliş yoxdur" yazısı göstərilir. TXT ixracı (`StringBuilder` → UTF-8 fayl) və **çoxsəhifəli çap önizləməsi** (`PrintDocument.PrintPage`, `e.HasMorePages`) |
| **Haqqında (`HaqqindaForm`)** | 920×660. Başlıq sətrində loqo, kitab rəfi plitəsi (`kitab.png`), "Elektron Kitabxana Sistemi" başlığı və "v1.0 · Emerald Shelf". `RichTextBox` içində formatlı mətn (başlıqlar Palatino, mətn Segoe UI): layihənin məqsədi, əsas imkanlar, dizayn, istifadə olunan WinForms alətləri, demo giriş. `TrackBar` ilə mətnin ölçüsü **80%–200%** (faiz canlı göstərilir), **"Rəng"** (`ColorDialog`), **"Şrift"** (`FontDialog`), **"Səs testi"** (`SystemSounds.Asterisk`), **"Sıfırla"** (100% zoom və ilkin mətn). Aşağıda müəllif sətri: `Hazırladı: [Ad Soyad]   |   Qrup: [Qrup nömrəsi]` |
| **Yedəkləmə (`MainForm → "Yedək al"`)** | `FolderBrowserDialog` ilə qovluq seçilir, bütün məlumat faylları, qablaqlar və elektron nüsxələr `KitabxanaYedek_yyyyMMdd_HHmmss` adlı tarixli qovluğa surət olunur (`Veriler.YedekAl`) |
| **Paneli yenilə (`MainForm → "Yenilə"`)** | `RefreshDashboard()` bütün göstəriciləri, rəfi, qaytarılmalıları və son verilişləri yeniləyir; alt pəncərələr bağlananda panel avtomatik yenilənir |

---

## 3. Şəkillər (Images qovluğu)

Bütün şəkillər `Images` qovluğundadır və **artıq hazır şəkillərlə (nümunə/placeholder) doludur** — proqram elə bu halda da tam işləyir.
Öz şəkillərinizi istifadə etmək istəyirsinizsə, eyni **fayl adı** ilə `Images` qovluğundakı faylları əvəz edin və proqramı yenidən **Build/Rebuild** edin.

| Fayl adı | Tövsiyə olunan ölçü | Harada istifadə olunur | Hazırkı şəkil |
|---|---|---|---|
| `logo.png` | 256×256 (şəffaf PNG) | Giriş ekranının brend paneli, Splash, əsas panelin üst zolağı, "Haqqında" səhifəsi | Tünd zümrüd medalyon, qızılı halqa, açıq kitab və qızılı əlfəcin |
| `kitab.png` | 256×256 | "Haqqında" səhifəsinin başlıq sətri (dekorativ plitə) | Perqament plitə üzərində rəngli kitab cildləri sırası |
| `menu_dashboard.png` | 48×48, ağ ikon, şəffaf | Üst naviqasiya: "İdarə paneli" | 2×2 yumru kafel |
| `menu_books.png` | 48×48, ağ ikon, şəffaf | Naviqasiya: "Kitablar"; "Kitab növləri" göstərici kartı; hesabatın "Veriliş sayı" kartı | Açıq kitab konturu |
| `menu_readers.png` | 48×48, ağ ikon, şəffaf | Naviqasiya: "Oxucular"; "Oxucular" göstərici kartı; giriş ekranında istifadəçi sahəsinin ikonu | İki nəfər |
| `menu_loans.png` | 48×48, ağ ikon, şəffaf | Naviqasiya: "Verilişlər"; "Verilmiş kitablar" kartı; "Kitab ver" düymələri; hesabatın "Aktiv" kartı | Mübadilə oxları |
| `menu_reports.png` | 48×48, ağ ikon, şəffaf | Naviqasiya: "Hesabatlar"; "Hesabatlar" sürətli düyməsi; "Qəbz / çap" və "Çap et" düymələri | Sütun diaqramı |
| `menu_about.png` | 48×48, ağ ikon, şəffaf | Naviqasiya: "Haqqında"; giriş ekranında şifrə sahəsinin ikonu | Məlumat (i) dairəsi |
| `menu_logout.png` | 48×48, ağ ikon, şəffaf | Üst zolaqdakı "Çıxış" düyməsi | Çıxış oxu |
| `menu_backup.png` | 48×48, ağ ikon, şəffaf | "Yedək al" sürətli düyməsi; qəbz pəncərəsində "TXT kimi saxla" | Tray + aşağı ox |
| `menu_clock.png` | 48×48, ağ ikon, şəffaf | "Gecikən kitablar" göstərici kartı; hesabatın "Gecikən" kartı | Saat |
| `menu_search.png` | 48×48, ağ ikon, şəffaf | Kitablar, Oxucular və Verilişlər səhifələrində axtarış sahəsinin ikonu | Lupu |
| `menu_plus.png` | 48×48, ağ ikon, şəffaf | "Oxucu əlavə et" sürətli düyməsi | Plus |
| `menu_return.png` | 48×48, ağ ikon, şəffaf | "Qaytar" düyməsi; hesabatın "Qaytarılan" kartı | Qaytarma oxu |

> İkonlar ağ rəngdə çəkilmiş şəffaf PNG-lərdir; proqram onları `Theme.IkonRengi(ad, rəng, ölçü)` metodu ilə istənilən rəngə boyayır (aktiv naviqasiyada ağ, passiv naviqasiyada açıq yaşıl, kartlarda zümrüd/qızılı/mavi/qırmızı).
> Giriş ekranının brend fonu və kitab rəfi, splash-ın progress zolağı, hero kartındakı 3D qablaqlar, "Rəfdə yenilər" rəfi, kitab qablaqları, diaqramlar və naviqasiya "həb"ləri **şəkil deyil** — onlar proqramın kodunda GDI+ ilə çəkilir (`LoginForm_Paint`, `SplashForm.pnlProgress_Paint`, `MainForm.pnlHero_Paint`, `pnlShelf_Paint`, `Theme.QablaqCiz`, `HesabatlarForm.pnlChart_Paint` və s.), ona görə əlavə şəkil tələb olunmur.
> Şəkil faylının adı dəyişdirilməməlidir; əks halda proqram həmin yeri boş göstərir (çökmür).
> `_gen_images.ps1` faylı bu şəkilləri yaradan köməkçi skriptdir — layihənin işləməsi üçün lazım deyil, silinə bilər.

---

## 4. Məlumatların saxlanması

Bütün məlumatlar proqramın işlədiyi qovluqda (`bin\Debug\net8.0-windows\Data\`) sadə mətn fayllarında, `|` ilə ayrılmış sahələrlə saxlanılır (UTF-8, BOM-suz):

- `Data\kitablar.txt` — kitablar (10 sahə): `Id|Ad|Muellif|Janr|Il|Sehife|Nusxe|Tesvir|Qablaq|Elektron`
  - `Nusxe` — kitabın ümumi nüsxə sayı; rəfdə olan say `Nusxe − aktiv verilişlər` kimi hesablanır (`Kitab.Movcud`).
  - `Qablaq` — `Qablaqlar` qovluğundakı fayl adı (boşdursa qablaq proqramla çəkilir).
  - `Elektron` — `Fayllar` qovluğundakı elektron nüsxənin fayl adı (yoxdursa boş).
- `Data\oxucular.txt` — oxucular (7 sahə): `Id|Ad|Telefon|Email|Unvan|Qeydiyyat (yyyy-MM-dd)|Qeyd`
- `Data\verilisler.txt` — verilişlər (9 sahə): `Id|Nomre|KitabId|OxucuId|VerilisTarixi (yyyy-MM-dd HH:mm)|QaytarmaTarixi (yyyy-MM-dd HH:mm)|Qaytarildi (1/0)|Faktiki (yyyy-MM-dd HH:mm və ya boş)|Qeyd`
  - `Nomre` — qəbz nömrəsi: `VX-YYYY-0001` (cari il üzrə ardıcıl).
  - `Qaytarildi = 0` və qaytarma tarixi keçmişdirsə, veriliş avtomatik **"Gecikib"** sayılır; əks halda **"Verilib"**; `Qaytarildi = 1` olduqda **"Qaytarılıb"**.
  - `Faktiki` — kitabın faktiki qaytarıldığı tarix/vaxt (qaytarılmayıbsa boş).
- `Data\Qablaqlar\` — kitablara yüklənmiş xüsusi qablaq şəkilləri (seçilən şəkil bu qovluğa surət olunur).
- `Data\Fayllar\` — kitabların elektron nüsxələri (PDF, EPUB, TXT və s.; seçilən fayl bu qovluğa surət olunur).

`Data` qovluğunu silmisinizsə, proqram növbəti açılışda onu yenidən nümunə verilərlə yaradır.
Fayllar `File.ReadAllLines` / `File.WriteAllLines` ilə oxunub-yazılır; tarixlər `CultureInfo.InvariantCulture` ilə formatlanır ki, sistem dilindən asılı olmasın. Mətnlərdəki `|` və sətir keçidləri yazılmazdan əvvəl `/` və boşluqla əvəz olunur (`Temizle`).

### Nümunə məlumatlar (`NumuneVerilerYarat`)

- **12 kitab** (`KTB-0001 … KTB-0012`, cəmi 42 nüsxə, ilk açılışda 35-i rəfdə):
  Ölülər (Cəlil Məmmədquluzadə, Bədii ədəbiyyat, 1909), Kiçik prins (Antuan de Sent-Ekzüperi, Uşaq ədəbiyyatı, 1943), Seçilmiş şerlər (Səməd Vurğun, Poeziya, 1956), Kitabi-Dədə Qorqud (Anonim, Tarix, 2018), Fəlsəfəyə giriş (Əli Quliyev, Fəlsəfə, 2016), Riyazi analizin əsasları (Məmməd İsmayılov, Dərslik, 2019), Alqoritmlərə giriş (Elçin Məmmədov, İnformatika, 2021), C# proqramlaşdırma əsasları (Rəşad Əliyev, İnformatika, 2022), Qarabağ: tarix və memarlıq (Elmar Hacıyev, Tarix, 2015), Kainatın qısa tarixi (Stiven Hokinq, Elmi, 1988), Psixologiyanın əsasları (Ülkər Əliyeva, Elmi, 2018), Xəmsə (Nizami Gəncəvi, Poeziya, 2012).
- **8 oxucu** (`OX-0001 … OX-0008`): Aysel Məmmədova, Elvin Quliyev, Nərmin Həsənova, Tural Əliyev, Leyla İsmayılova, Rəşad Süleymanov, Günel Abbasova, Kamran Cəfərov.
- **17 veriliş** (`VX-YYYY-0001 … VX-YYYY-0017`): **10 qaytarılıb, 5 aktiv ("Verilib"), 2 gecikib** (4 gün və 1 gün). Tarixlər proqramın ilk açıldığı günə nisbətən son 44 günü əhatə edir; veriliş müddəti 14 gün, qaytarma həddi saat 18:00.
- **3 nümunə elektron nüsxə** (`Data\Fayllar\`): `numune_oluler.txt`, `numune_alqoritm.txt`, `numune_proqram.txt` — uyğun olaraq KTB-0001, KTB-0007 və KTB-0008 kitablarına bağlıdır.
- Janrlar: Bədii ədəbiyyat, Elmi, Tarix, Fəlsəfə, Uşaq ədəbiyyatı, Dərslik, İnformatika, Poeziya. Status süzgəcləri: Hamısı, Verilmişlər, Qaytarılanlar, Gecikənlər.

---

## 5. Layihənin strukturu

```
ElektronKitabxanaSistemi/
├── ElektronKitabxanaSistemi.sln
├── ElektronKitabxanaSistemi.csproj   (.NET 8, UseWindowsForms; Images qovluğunu çıxışa kopyalayır)
├── Program.cs                     (giriş nöqtəsi: Veriler.Yukle → LoginForm → MainForm)
├── Theme.cs                       ("Emerald Shelf" palitrası, şriftlər, şəkil yükləmə və ikon boyama, yumru künc/düymə/grid stilləri, boş cədvəl mesajı, prosedur kitab qablağı çəkmə, çip, tarix formatı, çərçivəsiz pəncərə köməkçiləri)
├── Veriler.cs                     (Kitab, Oxucu, Verilis sinifləri + fayl əməliyyatları + axtarış/yeni Id + vəziyyət hesablamaları + qəbz sətirləri + yedək + nümunə verilər)
├── LoginForm.cs / .Designer.cs    (perqament fon, tünd yaşıl brend paneli, "oxucu bileti" kartı, ikonlu sahələr, demo çip)
├── SplashForm.cs / .Designer.cs   (yığcam yüklənmə ekranı, Timer + əl ilə çəkilən progress zolağı)
├── MainForm.cs / .Designer.cs     (üst tünd yaşıl naviqasiya, afişa kartı, 4 göstərici kartı, "Rəfdə yenilər" rəfi, qaytarılmalılar, son verilişlər, sürətli əmrlər)
├── KitablarForm.cs / .Designer.cs    (kitab CRUD, prosedur/xüsusi qablaq, elektron nüsxə, axtarış və süzgəclər)
├── OxucularForm.cs / .Designer.cs    (oxucu CRUD, bilet, axtarış, aktiv/tarixçə sütunları)
├── VerilislerForm.cs / .Designer.cs  (kitab verilişi, qaytarma, jurnal, status süzgəcləri, qəbz)
├── QebzForm.cs / .Designer.cs        (qəbz pəncərəsi: RichTextBox, çap, TXT saxla)
├── HesabatlarForm.cs / .Designer.cs  (tarix/status/janr süzgəcləri, statistika kartları, GDI+ diaqramlar, TXT ixracı, çap)
├── HaqqindaForm.cs / .Designer.cs    (layihə təsviri, zoom, rəng, şrift, səs testi, müəllif)
├── Images/                        (14 şəkil — yuxarıdakı cədvəl)
├── _gen_images.ps1                (şəkilləri yaradan köməkçi PowerShell skripti — məcburi deyil)
└── README.md
```

Bütün formalar Visual Studio dizaynerində açıla bilər (bütün ölçü/mövqe tənzimləmələri `InitializeComponent` daxilindədir, dövr/array istifadə olunmur), əlavə görkəm (düymə rəngləri, yumru künclər, cədvəl stili, şəkillər, qradiyentlər və dekorativ çəkilişlər) isə `Load` hadisəsində və `Paint` hadisələrində tətbiq olunur.

---

## 6. Müdafiəyə hazırlıq: 5 dəqiqəlik izah planı

1. **Giriş (30 san):** "Bu, C# Windows Forms ilə yazılmış Elektron Kitabxana Sistemidir. Dizaynı 'Emerald Shelf' adlanır: perqament fon, ağ kartlar, tünd zümrüd yaşıl üst zolaq, zümrüd və qızılı vurğular, Palatino serif başlıqlar və proqramla çəkilən kitab qablaqları. Əvvəlki layihələrdən fərqli olaraq burada yan panel yoxdur — naviqasiya üstdədir."
2. **Giriş və Splash (50 san):** `LoginForm` — çərçivəsiz, yumru künclü pəncərə (880×580). Perqament fondakı əyrilər və sol tünd yaşıl paneldəki kitab rəfi `LoginForm_Paint` hadisəsində `GraphicsPath`, `LinearGradientBrush`, `FillPath` ilə çəkilir. Sağda ağ kartda `BorderStyle.None` olan `TextBox`-lar yumru künclü panellər içindədir; fokus/xəta vəziyyəti panellərin `Paint` hadisəsində haşiyə rəngini dəyişir, `ErrorProvider` xətanı göstərir, səhv şifrədə `SystemSounds.Hand.Play()` işləyir. Düzgün girişdə `SplashForm` açılır: **Timer** hər `Tick`-də faizi artırır, əl ilə çəkilən progress zolağı `pnlProgress_Paint`-də yenilənir, status mətnləri dəyişir.
3. **Dashboard (1 dəq):** `MainForm` — üst zolaq tünd meşə yaşılıdır; naviqasiya düymələri `Theme.Yuvarla` ilə "həb" formasına salınır və `Theme.IkonRengi` ilə rənglənmiş ikonlar daşıyır. Afişa kartında 3D qablaqlar `pnlHero_Paint`-də `Graphics.TranslateTransform`/`RotateTransform` ilə əyilmiş vəziyyətdə çəkilir. **4 göstərici kartı** (`Veriler.Kitablar.Count`, `Veriler.Oxucular.Count`, qaytarılmamış verilişlər, `Veriler.Verilisler.Count(v => v.Gecikib)`), **"Rəfdə yenilər"** (`OrderByDescending(KitabVerilisSayi).Take(5)`), **"Qaytarılmalı olanlar"** (aktiv verilişlər, `OrderBy(QaytarmaTarixi).Take(4)`), **"Son verilişlər"** (`OrderByDescending(VerilisTarixi).Take(4)`) və **sürətli əmrlər**. Saat `Timer` ilə `az-Latn-AZ` mədəniyyətində yenilənir.
4. **Kitablar və Oxucular (1 dəq):** `KitablarForm` / `OxucularForm` — çərçivəsiz, yumru künclü pəncərələr, ağ başlıq, sürükləmə `Theme.PencereSurukle`, bağlama `✕`. Əlavə et, seç, yenilə, sil, təmizlə, axtar. `ErrorProvider` ilə validasiya (`FormuYoxla`), `OpenFileDialog` ilə qablaq (maks. 2 MB → `Data\Qablaqlar`) və elektron fayl (maks. 25 MB → `Data\Fayllar`) seçimi, hər əməliyyatdan sonra `Veriler.SaxlaKitablar()` / `SaxlaOxucular()` ilə fayla yazma. Qablaq yüklənməyibsə, `Theme.QablaqBitmapsi` kitabın adı, müəllifi və janrına görə cildi GDI+ ilə çəkir. Tarixçəsi olan kitab/oxucu silinmir; nüsxə sayı aktiv verilişlərdən az edilmir.
5. **Verilişlər və Qəbz (1 dəq 20 san):** `VerilislerForm` — `ComboBox` ilə oxucu və rəfdə olan kitab (elementlər `Secim(Id, mətn)` köməkçi sinfindədir), `NumericUpDown` ilə müddət (gün), `DateTimePicker` ilə veriliş tarixi. "Kitabı ver" → yoxlamalar (rəfdə nüsxə var?, eyni oxucuda eyni kitab yoxdur?, aktiv kitab sayı < 5?, qaytarma tarixi keçməyib?) → `Verilis` yaradılır (`Veriler.NomreYarat()` → `VX-YYYY-0018`), `SaxlaVerilisler()`, cədvəl yenilənir, `QebzForm` açılır. "Qaytar" → təsdiq (`MessageBox` Yes/No) → `Veriler.Qaytar(v)` faktiki tarixi yazır, statusu "Qaytarılıb" edir, nüsxəni rəfə qaytarır. `QebzForm` qəbz mətnini `Veriler.QebzSetirleri(v)` ilə `RichTextBox`-da göstərir, `PrintDocument` + `PrintPreviewDialog` ilə çap edir, `SaveFileDialog` ilə `.txt` faylına yazır.
6. **Hesabatlar (45 san):** `HesabatlarForm` — `DateTimePicker` ilə tarix aralığı (əks tarix avtomatik düzəldilir), status və janr süzgəcləri, `LINQ` (`Where`, `OrderByDescending`, `GroupBy`, `Take`), 4 statistika kartı, `pnlChart_Paint`-də GDI+ ilə sütun diaqramı (janra görə `LinearGradientBrush`, `FillPath`, `DrawString`, `DrawLine`), `pnlTop_Paint` və `pnlReaders_Paint`-də üfüqi reytinq zolaqları, `SaveFileDialog` ilə TXT ixracı, `PrintDocument` + `PrintPreviewDialog` ilə çoxsəhifəli çap.
7. **Yedək və Haqqında (20 san):** "Yedək al" (`FolderBrowserDialog`, `File.Copy` ilə `KitabxanaYedek_...` qovluğuna ehtiyat nüsxə); "Haqqında" — `RichTextBox`, `TrackBar` (zoom 80–200%), `ColorDialog`, `FontDialog`, səs testi. Sonda: "Bütün məlumatlar `Data` qovluğundakı mətn fayllarında saxlanılır."

### Mümkün suallar və qısa cavablar

- **Dizayn niyə belə fərqlidir?** Bu, standart Windows formaları da deyil, əvvəlki layihələrin təkrarı da deyil: yan panel əvəzinə üstdə tünd zümrüd naviqasiya zolağı, perqament fon, ağ kartlar, serif (Palatino) başlıqlar, qızılı vurğular, proqramla çəkilən qablaqlar və kitab rəfi. Bütün rənglər, şriftlər və ölçülər bir yerdən — `Theme` sinfindən idarə olunur.
- **"Emerald Shelf" nə deməkdir?** "Zümrüd Rəf" — zümrüd yaşılı əsas rəng, qızılı/tunc aksentlər və rəf/kitab motivlərinə əsaslanan dizayn konsepsiyasının adıdır.
- **Kitab qablaqları necə çəkilir?** `Theme.QablaqCiz(g, rect, ad, müəllif, janr, radius)` metodu GDI+ ilə cild çəkir: janra görə rəng qradiyenti (`Theme.JanrRengleri`), tünd onurğa zolağı, nazik qızılı çərçivə, yuxarıda janrın qısa adı, mərkəzdə kitabın adı (Palatino, sözlərə bölünərək), aşağıda müəllifin adı və qızılı xətt. Formadakı önizləmə üçün `Theme.QablaqBitmapsi` eyni işi `Bitmap` üzərində edir. İstifadəçi xüsusi qablaq yükləyibsə, `Theme.SekilYukle` ilə həmin şəkil göstərilir.
- **Qablaq və elektron fayl necə saxlanılır?** `OpenFileDialog` ilə seçilən qablaq (PNG/JPG, maks. 2 MB) `Data\Qablaqlar` qovluğuna, elektron nüsxə (maks. 25 MB) `Data\Fayllar` qovluğuna surət olunur; fayl adı `Qablaq`/`Elektron` sahələrində saxlanılır. "Aç" düyməsi faylı `Process.Start` (`UseShellExecute = true`) ilə sistemin standart proqramında açır.
- **Çərçivəsiz pəncərəni necə sürükləyirsiniz?** `Theme.PencereSurukle` metodu `user32.dll`-dən `ReleaseCapture` və `SendMessage` çağırışları ilə `WM_NCLBUTTONDOWN` mesajı göndərir; başlıq panelinin, başlıq yazılarının və formanın `MouseDown` hadisəsi bu metodu çağırır.
- **Küncləri necə yumrulaşdırırsınız?** `Theme.YuvarlaqYol` metodu `GraphicsPath` ilə yumru düzbucaqlı qurur; `Theme.Yuvarla(control, radius)` onu elementin `Region`-una təyin edir, `Theme.Cerceve(form, radius)` pəncərənin özünü, `Theme.KartCerceve(panel, radius)` ağ panelləri yumru künclü karta çevirir, `Theme.Dugme` / `Theme.YumshakDugme` isə düymələri düz (flat) və yumru edir (birincisi tünd fon + ağ mətn, ikincisi pastel fon + tünd mətn).
- **İkonların rəngi necə dəyişir?** `menu_*.png` ikonları ağ rəngdə şəffaf PNG-lərdir. `Theme.IkonRengi(ad, rəng, ölçü)` ağ ikonu kiçik bitmap-ə çəkib `ImageAttributes` + `ColorMatrix` ilə hədəf rəngə vurur (şəffaflıq dəyişmir) və `PictureBox`/`Button.Image`-ə verir.
- **Timer nədir?** Müəyyən intervalla `Tick` hadisəsini işlədən komponentdir. Bizdə splash-da progress, əsas formada canlı saat üçün istifadə olunub.
- **ErrorProvider nə edir?** Yanlış doldurulmuş elementin yanında qırmızı ikon və mesaj göstərir; `SetError(control, mesaj)` ilə.
- **Məlumatlar hansı siniflərdədir?** `Kitab`, `Oxucu`, `Verilis` — `Veriler.cs` faylında. `List<T>` kolleksiyalarında saxlanılır (`Veriler.Kitablar`, `Veriler.Oxucular`, `Veriler.Verilisler`).
- **Veriliş statusu necə müəyyən olunur?** `Verilis.Status` xassəsi: `Qaytarildi` doğrudursa — "Qaytarılıb"; deyilsə və cari vaxt `QaytarmaTarixi`-dən keçibsə — "Gecikib"; əks halda — "Verilib". `GecikmeGun` və `QalanGun` müvafiq olaraq gecikmə və qalan günləri hesablayır. `Veriler.StatusUygundur(v, status)` süzgəc üçün istifadə olunur ("Verilmişlər" = qaytarılmayıb və gecikməyib).
- **Kitab veriləndə hansı yoxlamalar aparılır?** Oxucu və kitab seçilibmi; kitabın rəfdə nüsxəsi varmı (`Movcud > 0`); həmin oxucuda həmin kitabın aktiv nüsxəsi yoxdurmu; oxucunun aktiv kitab sayı 5-dən azdırmı; hesablanmış qaytarma tarixi keçmiş deyilsə (keçmişdirsə təsdiq soruşulur). Uğurlu verilişdə nüsxə `Nusxe − aktiv` düsturu ilə azalır (`Veriler.AktivVerilisSayi`), `verilisler.txt` yenilənir.
- **Qaytarma necə işləyir?** Yalnız aktiv (qaytarılmamış) veriliş seçilə bilər; təsdiqdən sonra `Veriler.Qaytar(v)` `Qaytarildi = true`, `Faktiki = DateTime.Now` yazır və `SaxlaVerilisler()` çağırır. Kitabın `Movcud` sayı avtomatik artır, jurnal sətri "Qaytarılıb" olur. Artıq qaytarılmış verilişi təkrar qaytarmaq heç nəyi dəyişmir.
- **Qəbz nömrəsi necə yaranır?** `Veriler.NomreYarat()` cari ildəki ən böyük `VX-YYYY-NNNN` nömrəsini tapıb bir artırır (`VX-2026-0018`). Kitab kodu `KTB-0001`, oxucu bileti `OX-0001` də eyni məntiqlə (`YeniKitabId`, `YeniOxucuId`) yaranır.
- **Eyni kitab eyni oxucuya iki dəfə verilirmi?** Xeyr — əks halda oxucuda artıq həmin kitabın qaytarılmamış nüsxəsi olduğu yoxlanılır və xəta göstərilir. Bir oxucuya eyni vaxtda ən çox 5 kitab verilə bilər.
- **Nüsxə və silmə qadağaları nədir?** Kitabın nüsxə sayı onun aktiv verilişlərinin sayından az edilə bilməz; veriliş tarixçəsi olan kitab və ya oxucu silinmir (`KitabVerilisdəVarmi`, `OxucuVerilisdəVarmi`) — bu, uçotun bütövlüyünü qoruyur. Tarixçəsiz kitab/oxucu təsdiqdən sonra silinir.
- **Axtarış necə işləyir?** `TextChanged` hadisəsində cədvəl yenidən doldurulur; LINQ `Where` ilə `IndexOf(..., StringComparison.CurrentCultureIgnoreCase) >= 0` yoxlanılır: kitablarda ad, müəllif, kod, janr, il; oxucularda ad, bilet, telefon, e-poçt, ünvan; verilişlərdə qəbz №, oxucu adı, bilet, kitab adı, kitab kodu.
- **Fayl necə oxunur/yazılır?** `File.ReadAllLines` / `File.WriteAllLines` (UTF-8), sətirlər `|` ilə ayrılıb `Split` ilə hissələrə bölünür; zədələnmiş sətir proqramı çökdürmür, sadəcə ötürülür. Boş `Data` qovluğunda `NumuneVerilerYarat()` işə düşür.
- **Diaqramlar necə çəkilir?** `pnlChart_Paint`-də süzgəcə uyğun verilişlər janrlar üzrə sayılır, ən böyük dəyərə görə şkala hesablanır, hər janr üçün `LinearGradientBrush` və `FillPath` ilə yumru sütunlar, `DrawString` ilə dəyər və qısa janr adı, `DrawLine` ilə köməkçi xətlər çəkilir. `pnlTop_Paint` və `pnlReaders_Paint`-də oxşar qaydada üfüqi zolaqlar çəkilir. Məlumat yoxdursa "Seçilmiş süzgəcə uyğun veriliş yoxdur." yazısı göstərilir.
- **Hesabat faylda necə saxlanılır?** `StringBuilder` ilə başlıq, süzgəc məlumatları, statistikalar, reytinqlər və cədvəl yığılır, `SaveFileDialog` ilə seçilən yerə UTF-8 (BOM-suz) yazılır.
- **Çap necə işləyir?** `PrintDocument.PrintPage` hadisəsində səhifə `e.Graphics` üzərinə çəkilir; sətirlər bitəndə `e.HasMorePages = true` verilir və növbəti səhifə başlayır. Qəbz sətirləri `Consolas` şrifti ilə `Veriler.QebzSetirleri` metodunda hazırlanır. `PrintPreviewDialog` nəticəni ekranda göstərir.
- **Yedək nədir?** `Veriler.YedekAl` metodu əvvəlcə `Saxla()` çağırır, sonra `Data` qovluğundakı 3 `.txt` faylını və `Qablaqlar`, `Fayllar` qovluqlarını `KitabxanaYedek_yyyyMMdd_HHmmss` adlı yeni qovluğa surət edir (`Directory.CreateDirectory`, `File.Copy`) və yaradılan qovluğun yolunu qaytarır.
- **Hansı dialoqlar var?** `OpenFileDialog` (qablaq və elektron fayl), `SaveFileDialog` (qəbz və hesabatı TXT kimi saxlama), `FolderBrowserDialog` (yedək qovluğu), `ColorDialog` (mətn rəngi), `FontDialog` (şrift), `MessageBox` (təsdiq/xəbərdarlıq), `PrintPreviewDialog` (çap önizləməsi).

---

## 7. Dəyişdirilməli yerlər

- **Müəllif adı və qrup:** `HaqqindaForm.Designer.cs` faylında `lblMuellif.Text` sətrini öz adınız və qrupunuzla dəyişin (hazırda: `Hazırladı: [Ad Soyad]   |   Qrup: [Qrup nömrəsi]`).
- **Şəkillər:** `Images` qovluğundakı faylları eyni adla əvəz edin (yuxarıdakı cədvələ baxın).
- **Giriş məlumatları:** `Veriler.cs` → `GirisYoxla` metodu (`admin` / `1234`).
- **Nümunə məlumatlar:** `Veriler.cs` → `NumuneVerilerYarat` metodu (ilk açılışda yaranan kitablar, oxucular, verilişlər və nümunə e-kitablar).
- **Janrlar və status süzgəcləri:** `Veriler.cs` → `Janrlar`, `StatusFilterleri` massivləri; janr rəngləri və qısa adları `Theme.cs` → `JanrRengleri`, `JanrQisa`.
- **Rənglər və şriftlər:** `Theme.cs` faylı (`Primary`, `PrimaryDark`, `PrimarySoft`, `Accent`, `AccentDark`, `Gold`, `Bg`, `Surface`, `SurfaceTint`, `SageSoft`, `SidebarBg`, `SidebarHover`, `TextDark`, `TextSoft`, `TextMuted`, `Border`, `Danger`, `Success`, `Info`, `BasliqAilesi`, `MetnAilesi`, `MonoAilesi`).
