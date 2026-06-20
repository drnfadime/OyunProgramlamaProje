using UnityEngine;
using TMPro;
#if UNITY_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System; // Gerçek zamanlı saat işlemleri için gerekli!
using System.Collections.Generic;

[System.Serializable]
public class SiberKelime
{
    public string ipucu;
    public string kelime;
}

[System.Serializable]
public class SiberKat
{
    public SiberKelime[] kelimeler;
    public string katAnaSifresi;
    public string anaSifreIpucu;
}

public class ScoreManager : MonoBehaviour
{
    public TextMeshProUGUI skorYazisi;
    public TextMeshProUGUI skorYazisi1; // Sol Oyuncu Skor Yazısı (P1)
    public TextMeshProUGUI skorYazisi2; // Sağ Oyuncu Skor Yazısı (P2)
    public TextMeshProUGUI canYazisi;
    public TextMeshProUGUI canYazisi1; // Sol oyuncu can yazısı (P1)
    public TextMeshProUGUI canYazisi2; // Sağ oyuncu can yazısı (P2)
    public Slider canBari1; // Sol Oyuncu Can Barı (P1)
    public Slider canBari2; // Sağ Oyuncu Can Barı (P2)
    public GameObject gameOverPaneli;
    public TextMeshProUGUI bitisSkorYazisi;
    public GameObject anaMenuPaneli;

    // --- SİBER KULE KAT SİSTEMİ ---
    public SiberKat[] kuleKatlari;
    public int mevcutKatIndex = 0; // Geriye dönük uyumluluk için bırakıldı, kullanılmayacak
    public int mevcutKatIndex1 = 0; // Sol oyuncu katı (P1)
    public int mevcutKatIndex2 = 0; // Sağ oyuncu katı (P2)
    
    // --- YENİ: İKİ AYRI TERMİNAL VE İLERLEME ---
    public TextMeshProUGUI terminalText1; // Oyuncu 1 Ekranı (Sol)
    public TextMeshProUGUI terminalText2; // Oyuncu 2 Ekranı (Sağ)
    public List<char> bulunanHarfler1 = new List<char>();
    public List<char> bulunanHarfler2 = new List<char>();

    // --- SES SİSTEMİ ---
    public AudioSource sesOynatici;
    public AudioClip dogruHarfSesi;
    public AudioClip yanlisHarfSesi;
    public AudioClip katGecildiSesi;

    // --- ZORLUK SİSTEMİ ---
    public float oyunHizi = 300f;
    public float oyunHizi1 = 300f; // P1 harf düşme hızı
    public float oyunHizi2 = 300f; // P2 harf düşme hızı
    public float katBasiHizArtisi = 50f;

    // --- YENİ: Ban Sistemi İçin Değişkenler ---
    public TextMeshProUGUI banSayaciText;
    public GameObject oyunaBaslaButonu;
    public GameObject dikeyCizgi; // Ortadaki dikey yeşil çizgi
    private int banSuresiSaniye = 10800; // 3 saat = 10800 saniye

    // --- GÖRSEL EFEKTLER (SİREN) ---
    public Image alarmGorseli; // Geriye dönük uyumluluk için
    public Image alarmGorseli1; // Sol (P1) Alarm Görseli
    public Image alarmGorseli2; // Sağ (P2) Alarm Görseli
    private Coroutine alarmCoroutine; // Geriye dönük uyumluluk
    private Coroutine alarmCoroutine1;
    private Coroutine alarmCoroutine2;

    // --- SABOTAJ SİSTEMİ (İki Kişilik Oyun İçin) ---
    bool sabotajAktifMi = false;
    float sabotajBeklemeSuresi = 15f;
    float sonSabotajZamani = -15f;
    bool anaSifreAsamasindaMi = false; // Geriye dönük uyumluluk
    public bool anaSifreAsamasindaMi1 = false;
    public bool anaSifreAsamasindaMi2 = false;

    // --- GEÇİŞ DURUMLARI (YENİ) ---
    [HideInInspector] public bool isTransitioning1 = false;
    [HideInInspector] public bool isTransitioning2 = false;

    // --- REKABETÇİ VERSUS SİSTEMİ ---
    int can1 = 10;
    int can2 = 10;
    public int Can1 => can1;
    public int Can2 => can2;
    public int GetPlayerCan(int player) => (player == 1) ? can1 : can2;

    int p1Galibiyet = 0;
    int p2Galibiyet = 0;
    int p1DogruSayisi = 0;
    int p2DogruSayisi = 0;
    int p1HataSayisi = 0;
    int p2HataSayisi = 0;

    void Start()
    {
        can1 = 10;
        can2 = 10;
        p1DogruSayisi = 0;
        p2DogruSayisi = 0;
        p1HataSayisi = 0;
        p2HataSayisi = 0;

        // Kaldığı yerden devam etme kontrolü
        if (PlayerPrefs.HasKey("KayitliKatIndex1"))
        {
            mevcutKatIndex1 = PlayerPrefs.GetInt("KayitliKatIndex1");
            mevcutKatIndex2 = PlayerPrefs.GetInt("KayitliKatIndex2", mevcutKatIndex1);
            p1Galibiyet = PlayerPrefs.GetInt("KayitliP1Galibiyet", 0);
            p2Galibiyet = PlayerPrefs.GetInt("KayitliP2Galibiyet", 0);
            Debug.Log("Kayıtlı siber ilerleme yüklendi! P1 Kat: " + (mevcutKatIndex1 + 1) + " | P2 Kat: " + (mevcutKatIndex2 + 1));
        }
        else if (PlayerPrefs.HasKey("KayitliKatIndex"))
        {
            int oldKat = PlayerPrefs.GetInt("KayitliKatIndex");
            mevcutKatIndex1 = oldKat;
            mevcutKatIndex2 = oldKat;
            p1Galibiyet = PlayerPrefs.GetInt("KayitliP1Galibiyet", 0);
            p2Galibiyet = PlayerPrefs.GetInt("KayitliP2Galibiyet", 0);
            Debug.Log("Eski kayıtlı siber ilerleme yüklendi! Kat: " + (oldKat + 1));
        }
        else
        {
            mevcutKatIndex1 = 0;
            mevcutKatIndex2 = 0;
            p1Galibiyet = 0;
            p2Galibiyet = 0;
        }

        oyunHizi1 = oyunHizi + mevcutKatIndex1 * katBasiHizArtisi;
        oyunHizi2 = oyunHizi + mevcutKatIndex2 * katBasiHizArtisi;

        CanlariGuncelle();
        SkorlariGuncelle();
        if (gameOverPaneli != null) gameOverPaneli.SetActive(false);
        if (anaMenuPaneli != null) anaMenuPaneli.SetActive(true);
        if (dikeyCizgi != null) dikeyCizgi.SetActive(false); // Menüdeyken çizgiyi gizle
        if (terminalText1 != null) terminalText1.gameObject.SetActive(false); // Menüdeyken sol terminali gizle
        if (terminalText2 != null) terminalText2.gameObject.SetActive(false); // Menüdeyken sağ terminali gizle
        Time.timeScale = 0f;

        // Başlangıçta alarm kapalı olsun
        AlarmDurdur();

        // Oyun açılır açılmaz Ban kontrolü yap
        BanKontroluYap();

        // Eğer Inspector'da kat kurulmamışsa veya sadece 1 kat bırakılmışsa, 10 katı koddan otomatik yükle!
        if (kuleKatlari == null || kuleKatlari.Length <= 1)
        {
            VarsayilanKatlariYukle();
        }

        // Oyuna başlarken başlangıç harflerini otomatik açıyoruz
        bulunanHarfler1.Clear();
        bulunanHarfler2.Clear();
        BaslangicHarfleriniAc(2, 1);
        BaslangicHarfleriniAc(2, 2);
        DigerOyuncununHarfleriniOtomatikAc(1);
        DigerOyuncununHarfleriniOtomatikAc(2);

        // Oyun başlar başlamaz şık terminal ekranlarımızı ilk kez çiziyoruz
        TerminalEkraniniCiz(1);
        TerminalEkraniniCiz(2);
    }

    void Update()
    {
        // Menüdeyken sürekli ban süresini güncelle (panel atanmamışsa çökmeyi önle)
        if (anaMenuPaneli != null && anaMenuPaneli.activeSelf)
        {
            BanKontroluYap();
        }

        // --- YENİ: Gelişmiş Giriş Sistemi Desteği ---
        bool ctrlPressed = false;
        bool shiftPressed = false;
        bool hPressedThisFrame = false;
        bool spacePressedThisFrame = false;

#if UNITY_INPUT_SYSTEM
        if (Keyboard.current != null)
        {
            ctrlPressed = Keyboard.current.leftCtrlKey.isPressed || Keyboard.current.rightCtrlKey.isPressed;
            shiftPressed = Keyboard.current.leftShiftKey.isPressed || Keyboard.current.rightShiftKey.isPressed;
            hPressedThisFrame = Keyboard.current.hKey.wasPressedThisFrame;
            spacePressedThisFrame = Keyboard.current.spaceKey.wasPressedThisFrame;
        }
#endif

        // Eski Input Manager Fallback
        if (!ctrlPressed && !shiftPressed && !hPressedThisFrame && !spacePressedThisFrame)
        {
            ctrlPressed = Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl);
            shiftPressed = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
            hPressedThisFrame = Input.GetKeyDown(KeyCode.H);
            spacePressedThisFrame = Input.GetKeyDown(KeyCode.Space);
        }

        // --- YENİ: DEVELOPER CHEAT (Geliştirici Hilesi) ---
        // Ctrl + Shift + H tuşlarına aynı anda basılırsa banı kaldır!
        if (ctrlPressed && shiftPressed && hPressedThisFrame)
        {
            PlayerPrefs.DeleteKey("IpBanTarihi"); // Hafızadaki banı sil
            Debug.Log("GELİŞTİRİCİ HİLESİ AKTİF: IP Ban Kaldırıldı!");
            BanKontroluYap(); // Ekranı hemen güncelle
        }

        // --- SABOTAJ TETİKLEME (5. Kat ve sonrasında SPACE tuşu ile) ---
        if (mevcutKatIndex1 >= 4 || mevcutKatIndex2 >= 4)
        {
            if (spacePressedThisFrame)
            {
                SabotajTetikle();
            }
        }
    }

    void BanKontroluYap()
    {
        // Eğer hafızada bir ban kaydı varsa
        if (PlayerPrefs.HasKey("IpBanTarihi"))
        {
            // Hafızadaki kaydı tekrar gerçek saat formatına (DateTime) çevir.
            // Yeni format: Ticks (bölge/dil ayarından bağımsız). Eski string formatını da yedek olarak dene.
            string kayit = PlayerPrefs.GetString("IpBanTarihi");
            DateTime banTarihi;

            if (long.TryParse(kayit, System.Globalization.NumberStyles.Integer, System.Globalization.CultureInfo.InvariantCulture, out long banTicks))
            {
                banTarihi = new DateTime(banTicks);
            }
            else if (!DateTime.TryParse(kayit, System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out banTarihi)
                     && !DateTime.TryParse(kayit, out banTarihi))
            {
                // Kayıt okunamadıysa bozuktur; banı kaldır ve sistemi aç
                PlayerPrefs.DeleteKey("IpBanTarihi");
                SistemiAc();
                return;
            }

            // Şu anki saat ile ban yediği saat arasındaki farkı bul
            TimeSpan gecenSure = DateTime.Now - banTarihi;

            // Eğer ceza süresi henüz dolmadıysa
            if (gecenSure.TotalSeconds < banSuresiSaniye)
            {
                int kalanSaniyeToplam = banSuresiSaniye - (int)gecenSure.TotalSeconds;
                int saat = kalanSaniyeToplam / 3600;
                int dakika = (kalanSaniyeToplam % 3600) / 60;
                int saniye = kalanSaniyeToplam % 60;

                // Butonu gizle, kırmızı yazıyı göster
                if (oyunaBaslaButonu != null) oyunaBaslaButonu.SetActive(false);
                if (banSayaciText != null)
                {
                    banSayaciText.gameObject.SetActive(true);
                    banSayaciText.text = string.Format("IP BAN YEDİNİZ!\nKalan Süre: {0:D2}:{1:D2}:{2:D2}", saat, dakika, saniye);
                }
            }
            else
            {
                // Süre dolduysa banı kaldır
                PlayerPrefs.DeleteKey("IpBanTarihi");
                SistemiAc();
            }
        }
        else
        {
            SistemiAc();
        }
    }

    void SistemiAc()
    {
        // Ban yoksa butonu göster, uyarıyı gizle
        if (oyunaBaslaButonu != null) oyunaBaslaButonu.SetActive(true);
        if (banSayaciText != null) banSayaciText.gameObject.SetActive(false);
    }

    void CanlariGuncelle()
    {
        if (canYazisi1 != null) canYazisi1.text = "Can: " + can1;
        if (canYazisi2 != null) canYazisi2.text = "Can: " + can2;
        if (canYazisi != null) canYazisi.text = "P1 Can: " + can1 + " | P2 Can: " + can2;

        if (canBari1 != null)
        {
            canBari1.minValue = 0;
            canBari1.maxValue = 10;
            canBari1.value = can1;
        }
        if (canBari2 != null)
        {
            canBari2.minValue = 0;
            canBari2.maxValue = 10;
            canBari2.value = can2;
        }
    }

    void SkorlariGuncelle()
    {
        if (skorYazisi1 != null) skorYazisi1.text = "Score : " + p1Galibiyet.ToString("D4");
        if (skorYazisi2 != null) skorYazisi2.text = "Score : " + p2Galibiyet.ToString("D4");
        if (skorYazisi != null) skorYazisi.text = "P1: " + p1Galibiyet + " | P2: " + p2Galibiyet;
    }

    public void OyunuBaslat()
    {
        if (anaMenuPaneli != null) anaMenuPaneli.SetActive(false);
        if (dikeyCizgi != null) dikeyCizgi.SetActive(true); // Oyun başlarken çizgiyi göster
        if (terminalText1 != null) terminalText1.gameObject.SetActive(true); // Sol terminali göster
        if (terminalText2 != null) terminalText2.gameObject.SetActive(true); // Sağ terminali göster
        Time.timeScale = 1f;

        // Başlangıçta kelimelerin tamamlanmış olup olmadığını kontrol et
        KatGecisKontrolu(1);
        KatGecisKontrolu(2);
    }

    public void SkorEkle(int player)
    {
        if (player == 1) p1DogruSayisi++;
        else if (player == 2) p2DogruSayisi++;
    }

    public void CanKaybet(int player)
    {
        if (player == 1)
        {
            can1--;
            p1HataSayisi++;
            if (can1 < 0) can1 = 0;
        }
        else if (player == 2)
        {
            can2--;
            p2HataSayisi++;
            if (can2 < 0) can2 = 0;
        }

        CanlariGuncelle();

        // İki oyuncunun da canı bittiyse (sistem çöktüyse) hemen katı bitir (Game Over yap)
        if (can1 <= 0 && can2 <= 0)
        {
            AlarmDurdur(); // Ölünce alarmı durdur!

            // --- YENİ: Can sıfırlandığında o anki saati hafızaya kaydet (BAN AT) ve ilerlemeyi kaydet ---
            PlayerPrefs.SetString("IpBanTarihi", DateTime.Now.Ticks.ToString(System.Globalization.CultureInfo.InvariantCulture));
            PlayerPrefs.SetInt("KayitliKatIndex1", mevcutKatIndex1);
            PlayerPrefs.SetInt("KayitliKatIndex2", mevcutKatIndex2);
            PlayerPrefs.SetInt("KayitliP1Galibiyet", p1Galibiyet);
            PlayerPrefs.SetInt("KayitliP2Galibiyet", p2Galibiyet);
            PlayerPrefs.Save();

            if (gameOverPaneli != null) gameOverPaneli.SetActive(true);
            if (dikeyCizgi != null) dikeyCizgi.SetActive(false); // Game Over panelindeyken çizgiyi gizle
            if (terminalText1 != null) terminalText1.gameObject.SetActive(false); // Sol terminali gizle
            if (terminalText2 != null) terminalText2.gameObject.SetActive(false); // Sağ terminali gizle
            
            string nihaiKazanan = "";
            if (p1Galibiyet > p2Galibiyet) nihaiKazanan = "OYUNCU 1 DAHA İYİYDİ!";
            else if (p2Galibiyet > p1Galibiyet) nihaiKazanan = "OYUNCU 2 DAHA İYİYDİ!";
            else nihaiKazanan = "BERABERE!";

            if (bitisSkorYazisi != null) bitisSkorYazisi.text = "SİSTEM ÇÖKTÜ!\n" + nihaiKazanan + "\n\nP1: " + p1Galibiyet + " | P2: " + p2Galibiyet;
            Time.timeScale = 0f;
        }
    }

    public void TerminalEkraniniCiz(int player)
    {
        if (player == 1)
        {
            if (terminalText1 != null)
            {
                SiberKat suAnkiKat = kuleKatlari[mevcutKatIndex1];
                string metin1 = "";
                if (!anaSifreAsamasindaMi1)
                {
                    metin1 = "\n\n<color=#00FF00>--- P1 ALT SİSTEMLERİ ---</color>\n\n";
                    foreach (SiberKelime sKelime in suAnkiKat.kelimeler)
                    {
                        if (string.IsNullOrEmpty(sKelime.kelime)) continue;
                        metin1 += "<color=#FFFF00>" + sKelime.ipucu + ":</color> ";
                        foreach (char harf in sKelime.kelime)
                        {
                            if (harf == ' ') metin1 += "  ";
                            else if (bulunanHarfler1.Contains(harf)) metin1 += harf + " ";
                            else metin1 += "_ ";
                        }
                        metin1 += "\n\n";
                    }
                }
                else
                {
                    metin1 = "\n\n<color=red>!!! ANA PROTOKOL (P1) !!!</color>\n\n";
                    metin1 += "<color=#FFFF00>GİZLİ ŞİFRE: " + suAnkiKat.anaSifreIpucu + "</color>\n\n";
                    foreach (char harf in suAnkiKat.katAnaSifresi)
                    {
                        if (harf == ' ') metin1 += "  ";
                        else if (bulunanHarfler1.Contains(harf)) metin1 += harf + " ";
                        else metin1 += "_ ";
                    }
                }
                terminalText1.text = metin1;
            }
        }
        else if (player == 2)
        {
            if (terminalText2 != null)
            {
                SiberKat suAnkiKat = kuleKatlari[mevcutKatIndex2];
                string metin2 = "";
                if (!anaSifreAsamasindaMi2)
                {
                    metin2 = "\n\n<color=#00FF00>--- P2 ALT SİSTEMLERİ ---</color>\n\n";
                    foreach (SiberKelime sKelime in suAnkiKat.kelimeler)
                    {
                        if (string.IsNullOrEmpty(sKelime.kelime)) continue;
                        metin2 += "<color=#FFFF00>" + sKelime.ipucu + ":</color> ";
                        foreach (char harf in sKelime.kelime)
                        {
                            if (harf == ' ') metin2 += "  ";
                            else if (bulunanHarfler2.Contains(harf)) metin2 += harf + " ";
                            else metin2 += "_ ";
                        }
                        metin2 += "\n\n";
                    }
                }
                else
                {
                    metin2 = "\n\n<color=red>!!! ANA PROTOKOL (P2) !!!</color>\n\n";
                    metin2 += "<color=#FFFF00>GİZLİ ŞİFRE: " + suAnkiKat.anaSifreIpucu + "</color>\n\n";
                    foreach (char harf in suAnkiKat.katAnaSifresi)
                    {
                        if (harf == ' ') metin2 += "  ";
                        else if (bulunanHarfler2.Contains(harf)) metin2 += harf + " ";
                        else metin2 += "_ ";
                    }
                }
                terminalText2.text = metin2;
            }
        }
    }

    public void TerminalEkraniniCiz()
    {
        TerminalEkraniniCiz(1);
        TerminalEkraniniCiz(2);
    }

    public void HarfDogrula(char vurulanHarf, int player)
    {
        if (Time.timeScale == 0f) return;

        vurulanHarf = char.ToUpperInvariant(vurulanHarf);
        
        // Zaten bulunmuşsa veya geçiş/can durumuna göre tuş algılama
        if (player == 1 && (isTransitioning1 || can1 <= 0 || bulunanHarfler1.Contains(vurulanHarf))) return;
        if (player == 2 && (isTransitioning2 || can2 <= 0 || bulunanHarfler2.Contains(vurulanHarf))) return;

        int katIndex = (player == 1) ? mevcutKatIndex1 : mevcutKatIndex2;
        SiberKat suAnkiKat = kuleKatlari[katIndex];
        bool harfDogruMu = false;

        bool anaSifreAsamasi = (player == 1) ? anaSifreAsamasindaMi1 : anaSifreAsamasindaMi2;

        if (!anaSifreAsamasi)
        {
            foreach (SiberKelime sKelime in suAnkiKat.kelimeler)
            {
                if (!string.IsNullOrEmpty(sKelime.kelime) && sKelime.kelime.Contains(vurulanHarf))
                {
                    harfDogruMu = true;
                    break;
                }
            }
        }
        else
        {
            if (!string.IsNullOrEmpty(suAnkiKat.katAnaSifresi) && suAnkiKat.katAnaSifresi.Contains(vurulanHarf))
            {
                harfDogruMu = true;
            }
        }

        if (harfDogruMu)
        {
            if (player == 1) bulunanHarfler1.Add(vurulanHarf);
            else if (player == 2) bulunanHarfler2.Add(vurulanHarf);

            SkorEkle(player);

            if (sesOynatici != null && dogruHarfSesi != null)
            {
                sesOynatici.PlayOneShot(dogruHarfSesi);
            }

            TerminalEkraniniCiz(player);
            KatGecisKontrolu(player);
        }
        else
        {
            CanKaybet(player);

            if (sesOynatici != null && yanlisHarfSesi != null)
            {
                sesOynatici.PlayOneShot(yanlisHarfSesi);
            }

            StartCoroutine(KameraSarsintisi(0.2f, 0.3f));
        }
    }

    // Bir harf, o an o oyuncu için GERÇEKTEN gerekli mi?
    // (Mevcut katın kelimesine/ana şifresine ait + henüz toplanmamış + geçiş/sabotaj/can durumu uygun)
    public bool HarfGerekliMi(char harf, int player)
    {
        if (Time.timeScale == 0f) return false;

        harf = char.ToUpperInvariant(harf);

        if (sabotajAktifMi) return false;
        if (player == 1 && (isTransitioning1 || can1 <= 0 || bulunanHarfler1.Contains(harf))) return false;
        if (player == 2 && (isTransitioning2 || can2 <= 0 || bulunanHarfler2.Contains(harf))) return false;

        int katIndex = (player == 1) ? mevcutKatIndex1 : mevcutKatIndex2;
        if (kuleKatlari == null || katIndex < 0 || katIndex >= kuleKatlari.Length) return false;
        SiberKat suAnkiKat = kuleKatlari[katIndex];

        bool anaSifreAsamasi = (player == 1) ? anaSifreAsamasindaMi1 : anaSifreAsamasindaMi2;

        if (!anaSifreAsamasi)
        {
            foreach (SiberKelime sKelime in suAnkiKat.kelimeler)
            {
                if (!string.IsNullOrEmpty(sKelime.kelime) && sKelime.kelime.Contains(harf))
                    return true;
            }
            return false;
        }
        else
        {
            return !string.IsNullOrEmpty(suAnkiKat.katAnaSifresi) && suAnkiKat.katAnaSifresi.Contains(harf);
        }
    }

    // Bir harf toplanmadan ekranın altına düştüğünde çağrılır.
    // Sadece gerekli bir harf kaçtıysa ceza uygulanır: 1 can + yanlış harf sesi.
    public void DusenHarfiIsle(char harf, int player)
    {
        if (!HarfGerekliMi(harf, player)) return;

        CanKaybet(player);

        if (sesOynatici != null && yanlisHarfSesi != null)
        {
            sesOynatici.PlayOneShot(yanlisHarfSesi);
        }
    }

    void KatGecisKontrolu(int player)
    {
        int katIndex = (player == 1) ? mevcutKatIndex1 : mevcutKatIndex2;
        SiberKat suAnkiKat = kuleKatlari[katIndex];
        bool asamaBittiMi = true;

        bool anaSifreAsamasi = (player == 1) ? anaSifreAsamasindaMi1 : anaSifreAsamasindaMi2;

        if (!anaSifreAsamasi)
        {
            foreach (SiberKelime sKelime in suAnkiKat.kelimeler)
            {
                if (string.IsNullOrEmpty(sKelime.kelime)) continue;
                foreach (char harf in sKelime.kelime)
                {
                    if (harf != ' ')
                    {
                        if (player == 1 && !bulunanHarfler1.Contains(harf)) { asamaBittiMi = false; break; }
                        if (player == 2 && !bulunanHarfler2.Contains(harf)) { asamaBittiMi = false; break; }
                    }
                }
            }

            if (asamaBittiMi) StartCoroutine(AnaSifreAsamasinaGecis(player));
        }
        else
        {
            foreach (char harf in suAnkiKat.katAnaSifresi)
            {
                if (harf != ' ')
                {
                    if (player == 1 && !bulunanHarfler1.Contains(harf)) { asamaBittiMi = false; break; }
                    if (player == 2 && !bulunanHarfler2.Contains(harf)) { asamaBittiMi = false; break; }
                }
            }

            if (asamaBittiMi) StartCoroutine(SonrakiKataGecisAnimasyonu(suAnkiKat.katAnaSifresi, player));
        }
    }

    System.Collections.IEnumerator AnaSifreAsamasinaGecis(int player)
    {
        if (player == 1) isTransitioning1 = true;
        else if (player == 2) isTransitioning2 = true;

        if (player == 1 && terminalText1 != null)
        {
            terminalText1.text = "<color=orange>ALT SİSTEMLERİ ÇÖKERTEN: OYUNCU 1</color>\n\n<color=red>ANA GÜVENLİK DUVARI DEVREYE GİRDİ...</color>";
        }
        else if (player == 2 && terminalText2 != null)
        {
            terminalText2.text = "<color=orange>ALT SİSTEMLERİ ÇÖKERTEN: OYUNCU 2</color>\n\n<color=red>ANA GÜVENLİK DUVARI DEVREYE GİRDİ...</color>";
        }

        // Sadece bu oyuncunun ekrandaki harflerini sil
        LetterMover[] ekrandakiHarfler = UnityEngine.Object.FindObjectsByType<LetterMover>(UnityEngine.FindObjectsSortMode.None);
        foreach (LetterMover harf in ekrandakiHarfler)
        {
            if (harf.ownerPlayer == player) Destroy(harf.gameObject);
        }

        yield return new WaitForSeconds(2.5f);

        if (player == 1)
        {
            anaSifreAsamasindaMi1 = true;
            bulunanHarfler1.Clear();
            DigerOyuncununHarfleriniOtomatikAc(1);
            isTransitioning1 = false;
            TerminalEkraniniCiz(1);
            AlarmBaslat(1);
            KatGecisKontrolu(1);
        }
        else if (player == 2)
        {
            anaSifreAsamasindaMi2 = true;
            bulunanHarfler2.Clear();
            DigerOyuncununHarfleriniOtomatikAc(2);
            isTransitioning2 = false;
            TerminalEkraniniCiz(2);
            AlarmBaslat(2);
            KatGecisKontrolu(2);
        }
    }

    System.Collections.IEnumerator SonrakiKataGecisAnimasyonu(string cozulmusSifre, int winner)
    {
        if (winner == 1) isTransitioning1 = true;
        else if (winner == 2) isTransitioning2 = true;

        AlarmDurdur(winner);
        if (sesOynatici != null && katGecildiSesi != null)
        {
            sesOynatici.PlayOneShot(katGecildiSesi);
        }

        if (winner == 1) p1Galibiyet++;
        else if (winner == 2) p2Galibiyet++;

        SkorlariGuncelle();

        string katKazananYazisi = "<color=green>OYUNCU " + winner + " KAZANDI!</color> (Kilit Kırıldı: " + cozulmusSifre + ")";
        
        if (winner == 1 && terminalText1 != null)
        {
            terminalText1.text = "<color=yellow>--- KAT BİTTİ ---</color>\n\n" + katKazananYazisi + "\n\n<color=white>Bir sonraki kata sızılıyor...</color>";
        }
        else if (winner == 2 && terminalText2 != null)
        {
            terminalText2.text = "<color=yellow>--- KAT BİTTİ ---</color>\n\n" + katKazananYazisi + "\n\n<color=white>Bir sonraki kata sızılıyor...</color>";
        }

        yield return new WaitForSeconds(3.5f);

        // Sadece geçiş yapan oyuncunun harflerini temizle
        LetterMover[] ekrandakiHarfler = UnityEngine.Object.FindObjectsByType<LetterMover>(UnityEngine.FindObjectsSortMode.None);
        foreach (LetterMover harf in ekrandakiHarfler)
        {
            if (harf.ownerPlayer == winner) Destroy(harf.gameObject);
        }

        if (winner == 1)
        {
            mevcutKatIndex1++;
            anaSifreAsamasindaMi1 = false;
            bulunanHarfler1.Clear();
            oyunHizi1 += katBasiHizArtisi;
            p1DogruSayisi = 0;
            p1HataSayisi = 0;
            can1 = 10;
        }
        else if (winner == 2)
        {
            mevcutKatIndex2++;
            anaSifreAsamasindaMi2 = false;
            bulunanHarfler2.Clear();
            oyunHizi2 += katBasiHizArtisi;
            p2DogruSayisi = 0;
            p2HataSayisi = 0;
            can2 = 10;
        }

        CanlariGuncelle();

        // Kaydetme işlemi
        PlayerPrefs.SetInt("KayitliKatIndex1", mevcutKatIndex1);
        PlayerPrefs.SetInt("KayitliKatIndex2", mevcutKatIndex2);
        PlayerPrefs.SetInt("KayitliP1Galibiyet", p1Galibiyet);
        PlayerPrefs.SetInt("KayitliP2Galibiyet", p2Galibiyet);
        PlayerPrefs.Save();

        int katIndex = (winner == 1) ? mevcutKatIndex1 : mevcutKatIndex2;

        if (katIndex >= kuleKatlari.Length)
        {
            // Oyun tamamen bitti!
            PlayerPrefs.DeleteKey("KayitliKatIndex1");
            PlayerPrefs.DeleteKey("KayitliKatIndex2");
            PlayerPrefs.DeleteKey("KayitliP1Galibiyet");
            PlayerPrefs.DeleteKey("KayitliP2Galibiyet");
            PlayerPrefs.Save();

            string nihaiKazanan = "";
            if (p1Galibiyet > p2Galibiyet) nihaiKazanan = "OYUNCU 1 ŞAMPİYON!";
            else if (p2Galibiyet > p1Galibiyet) nihaiKazanan = "OYUNCU 2 ŞAMPİYON!";
            else nihaiKazanan = "BERABERE!";

            if (bitisSkorYazisi != null) bitisSkorYazisi.text = "TÜM SİSTEME SIZILDI!\n\n" + nihaiKazanan + "\n\nP1: " + p1Galibiyet + " | P2: " + p2Galibiyet;
            if (gameOverPaneli != null) gameOverPaneli.SetActive(true);
            if (dikeyCizgi != null) dikeyCizgi.SetActive(false); // Çizgiyi gizle
            if (terminalText1 != null) terminalText1.gameObject.SetActive(false);
            if (terminalText2 != null) terminalText2.gameObject.SetActive(false);
            Time.timeScale = 0f;
        }
        else
        {
            BaslangicHarfleriniAc(2, winner);
            DigerOyuncununHarfleriniOtomatikAc(winner);
            
            if (winner == 1) isTransitioning1 = false;
            else if (winner == 2) isTransitioning2 = false;

            TerminalEkraniniCiz(winner);
            KatGecisKontrolu(winner);
        }
    }

    System.Collections.IEnumerator KameraSarsintisi(float sure, float siddet)
    {
        Vector3 orjinalPozisyon = UnityEngine.Camera.main.transform.position;
        float gecenZaman = 0f;
        while (gecenZaman < sure)
        {
            float x = UnityEngine.Random.Range(-1f, 1f) * siddet;
            float y = UnityEngine.Random.Range(-1f, 1f) * siddet;
            UnityEngine.Camera.main.transform.position = new Vector3(orjinalPozisyon.x + x, orjinalPozisyon.y + y, orjinalPozisyon.z);
            gecenZaman += Time.deltaTime;
            yield return null;
        }
        UnityEngine.Camera.main.transform.position = orjinalPozisyon;
    }

    public void OyunuYenidenBaslat()
    {
        Time.timeScale = 1f;
        UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
    }

    void BaslangicHarfleriniAc(int acilacakHarfSayisi, int player)
    {
        int katIndex = (player == 1) ? mevcutKatIndex1 : mevcutKatIndex2;
        SiberKat suAnkiKat = kuleKatlari[katIndex];
        List<char> buKattakiTumHarfler = new List<char>();

        foreach (SiberKelime sKelime in suAnkiKat.kelimeler)
        {
            if (string.IsNullOrEmpty(sKelime.kelime)) continue;
            foreach (char harf in sKelime.kelime)
            {
                if (harf != ' ' && GetPlayerForKey(harf) == player && !buKattakiTumHarfler.Contains(harf))
                {
                    buKattakiTumHarfler.Add(harf);
                }
            }
        }

        int gercekAcilacakSayi = Mathf.Min(acilacakHarfSayisi, buKattakiTumHarfler.Count - 1);
        if (gercekAcilacakSayi < 0) gercekAcilacakSayi = 0;

        if (player == 1)
        {
            List<char> p1Temp = new List<char>(buKattakiTumHarfler);
            for (int i = 0; i < gercekAcilacakSayi; i++)
            {
                if (p1Temp.Count > 0)
                {
                    int rIndex = UnityEngine.Random.Range(0, p1Temp.Count);
                    bulunanHarfler1.Add(p1Temp[rIndex]);
                    p1Temp.RemoveAt(rIndex);
                }
            }
        }
        else if (player == 2)
        {
            List<char> p2Temp = new List<char>(buKattakiTumHarfler);
            for (int i = 0; i < gercekAcilacakSayi; i++)
            {
                if (p2Temp.Count > 0)
                {
                    int rIndex = UnityEngine.Random.Range(0, p2Temp.Count);
                    bulunanHarfler2.Add(p2Temp[rIndex]);
                    p2Temp.RemoveAt(rIndex);
                }
            }
        }
    }

    void DigerOyuncununHarfleriniOtomatikAc(int player)
    {
        if (player == 1)
        {
            SiberKat suAnkiKat = kuleKatlari[mevcutKatIndex1];
            if (!anaSifreAsamasindaMi1)
            {
                foreach (SiberKelime sKelime in suAnkiKat.kelimeler)
                {
                    if (string.IsNullOrEmpty(sKelime.kelime)) continue;
                    foreach (char harf in sKelime.kelime)
                    {
                        if (harf == ' ') continue;
                        int owner = GetPlayerForKey(harf);
                        if (owner == 2)
                        {
                            if (!bulunanHarfler1.Contains(harf)) bulunanHarfler1.Add(harf);
                        }
                    }
                }
            }
            else
            {
                if (!string.IsNullOrEmpty(suAnkiKat.katAnaSifresi))
                {
                    foreach (char harf in suAnkiKat.katAnaSifresi)
                    {
                        if (harf == ' ') continue;
                        int owner = GetPlayerForKey(harf);
                        if (owner == 2)
                        {
                            if (!bulunanHarfler1.Contains(harf)) bulunanHarfler1.Add(harf);
                        }
                    }
                }
            }
        }
        else if (player == 2)
        {
            SiberKat suAnkiKat = kuleKatlari[mevcutKatIndex2];
            if (!anaSifreAsamasindaMi2)
            {
                foreach (SiberKelime sKelime in suAnkiKat.kelimeler)
                {
                    if (string.IsNullOrEmpty(sKelime.kelime)) continue;
                    foreach (char harf in sKelime.kelime)
                    {
                        if (harf == ' ') continue;
                        int owner = GetPlayerForKey(harf);
                        if (owner == 1)
                        {
                            if (!bulunanHarfler2.Contains(harf)) bulunanHarfler2.Add(harf);
                        }
                    }
                }
            }
            else
            {
                if (!string.IsNullOrEmpty(suAnkiKat.katAnaSifresi))
                {
                    foreach (char harf in suAnkiKat.katAnaSifresi)
                    {
                        if (harf == ' ') continue;
                        int owner = GetPlayerForKey(harf);
                        if (owner == 1)
                        {
                            if (!bulunanHarfler2.Contains(harf)) bulunanHarfler2.Add(harf);
                        }
                    }
                }
            }
        }
    }

    void AlarmBaslat(int player)
    {
        if (player == 1)
        {
            if (alarmCoroutine1 == null)
            {
                alarmCoroutine1 = StartCoroutine(AlarmFlasher1());
            }
        }
        else if (player == 2)
        {
            if (alarmCoroutine2 == null)
            {
                alarmCoroutine2 = StartCoroutine(AlarmFlasher2());
            }
        }
    }

    void AlarmDurdur(int player)
    {
        if (player == 1)
        {
            if (alarmCoroutine1 != null)
            {
                StopCoroutine(alarmCoroutine1);
                alarmCoroutine1 = null;
            }
            if (alarmGorseli1 != null)
            {
                alarmGorseli1.gameObject.SetActive(false);
            }
        }
        else if (player == 2)
        {
            if (alarmCoroutine2 != null)
            {
                StopCoroutine(alarmCoroutine2);
                alarmCoroutine2 = null;
            }
            if (alarmGorseli2 != null)
            {
                alarmGorseli2.gameObject.SetActive(false);
            }
        }
    }

    void AlarmDurdur()
    {
        AlarmDurdur(1);
        AlarmDurdur(2);
        if (alarmCoroutine != null)
        {
            StopCoroutine(alarmCoroutine);
            alarmCoroutine = null;
        }
        if (alarmGorseli != null)
        {
            alarmGorseli.gameObject.SetActive(false);
        }
    }

    System.Collections.IEnumerator AlarmFlasher1()
    {
        if (alarmGorseli1 == null) yield break;
        alarmGorseli1.gameObject.SetActive(true);
        while (true)
        {
            float alpha = (Mathf.Sin(Time.unscaledTime * 4f) + 1f) * 0.175f;
            alarmGorseli1.color = new Color(1f, 0f, 0f, alpha);
            yield return null;
        }
    }

    System.Collections.IEnumerator AlarmFlasher2()
    {
        if (alarmGorseli2 == null) yield break;
        alarmGorseli2.gameObject.SetActive(true);
        while (true)
        {
            float alpha = (Mathf.Sin(Time.unscaledTime * 4f) + 1f) * 0.175f;
            alarmGorseli2.color = new Color(1f, 0f, 0f, alpha);
            yield return null;
        }
    }

    public bool SabotajAktifMi()
    {
        return sabotajAktifMi;
    }

    public void SabotajTetikle()
    {
        if (Time.time - sonSabotajZamani >= sabotajBeklemeSuresi && !sabotajAktifMi && Time.timeScale > 0f)
        {
            StartCoroutine(SabotajSureci(3f)); // 3 saniyeliğine dondur
        }
    }

    System.Collections.IEnumerator SabotajSureci(float sure)
    {
        sabotajAktifMi = true;
        sonSabotajZamani = Time.time;

        // Siren/Alarm durumunu geçici olarak durdur
        bool alarmDurumu1 = alarmCoroutine1 != null;
        bool alarmDurumu2 = alarmCoroutine2 != null;
        AlarmDurdur(1);
        AlarmDurdur(2);

        if (alarmGorseli1 != null)
        {
            alarmGorseli1.gameObject.SetActive(true);
            alarmGorseli1.color = new Color(0f, 0.75f, 1f, 0.4f); // Mavi flaş rengi (Cyan)
        }
        if (alarmGorseli2 != null)
        {
            alarmGorseli2.gameObject.SetActive(true);
            alarmGorseli2.color = new Color(0f, 0.75f, 1f, 0.4f); // Mavi flaş rengi (Cyan)
        }

        if (terminalText1 != null && terminalText2 != null)
        {
            string msg = "<color=cyan>=== !!! SABOTAJ DETECTED !!! ===</color>\n\n<color=red>SİSTEM DONDURULDU!</color>\n\nSiber saldırı altında... (3 sn)";
            terminalText1.text = msg;
            terminalText2.text = msg;
        }

        yield return new WaitForSeconds(sure);

        if (alarmGorseli1 != null) alarmGorseli1.gameObject.SetActive(false);
        if (alarmGorseli2 != null) alarmGorseli2.gameObject.SetActive(false);
        sabotajAktifMi = false;

        if (anaSifreAsamasindaMi1 && alarmDurumu1) AlarmBaslat(1);
        if (anaSifreAsamasindaMi2 && alarmDurumu2) AlarmBaslat(2);

        TerminalEkraniniCiz(1);
        TerminalEkraniniCiz(2);
    }

    public int GetPlayerForKey(char key)
    {
        char upperKey = char.ToUpperInvariant(key);
        string player1Keys = "QWERTASDFGZXCVB";
        string player2Keys = "YUIOPHJKLNMĞÜŞİÖÇ";

        if (player1Keys.Contains(upperKey)) return 1;
        if (player2Keys.Contains(upperKey)) return 2;
        return 0; // Bilinmeyen tuş
    }

    void VarsayilanKatlariYukle()
    {
        kuleKatlari = new SiberKat[10];

        // Kat 1
        kuleKatlari[0] = new SiberKat
        {
            kelimeler = new SiberKelime[] {
                new SiberKelime { ipucu = "Yazilim Satiri", kelime = "KOD" },
                new SiberKelime { ipucu = "Otomatik Bot", kelime = "BOT" },
                new SiberKelime { ipucu = "Internet Agi", kelime = "WEB" }
            },
            katAnaSifresi = "SISTEM",
            anaSifreIpucu = "Guvenlik Alt Yapisi"
        };

        // Kat 2
        kuleKatlari[1] = new SiberKat
        {
            kelimeler = new SiberKelime[] {
                new SiberKelime { ipucu = "Internet Adresi", kelime = "IP" },
                new SiberKelime { ipucu = "Iletisim Kapisi", kelime = "PORT" },
                new SiberKelime { ipucu = "Sunucu Yanit Testi", kelime = "PING" }
            },
            katAnaSifresi = "ROUTER",
            anaSifreIpucu = "Yonlendirici Cihaz"
        };

        // Kat 3
        kuleKatlari[2] = new SiberKat
        {
            kelimeler = new SiberKelime[] {
                new SiberKelime { ipucu = "Sifreleme Anahtari", kelime = "KEY" },
                new SiberKelime { ipucu = "Sistem Gunlugu", kelime = "LOG" },
                new SiberKelime { ipucu = "Guvenlik Pini", kelime = "PIN" }
            },
            katAnaSifresi = "PAROLA",
            anaSifreIpucu = "Giris Sifresi"
        };

        // Kat 4
        kuleKatlari[3] = new SiberKat
        {
            kelimeler = new SiberKelime[] {
                new SiberKelime { ipucu = "Zarafli Yazilim", kelime = "VIRUS" },
                new SiberKelime { ipucu = "Truva Ati", kelime = "TRUVA" },
                new SiberKelime { ipucu = "Istenmeyen Posta", kelime = "SPAM" }
            },
            katAnaSifresi = "MALWARE",
            anaSifreIpucu = "Zarafli Yazilim Turu"
        };

        // Kat 5
        kuleKatlari[4] = new SiberKat
        {
            kelimeler = new SiberKelime[] {
                new SiberKelime { ipucu = "Araci Sunucu", kelime = "PROXY" },
                new SiberKelime { ipucu = "Alan Adi Servisi", kelime = "DNS" },
                new SiberKelime { ipucu = "Guvenli Tunel", kelime = "VPN" }
            },
            katAnaSifresi = "FIREWALL",
            anaSifreIpucu = "Guvenlik Duvari"
        };

        // Kat 6
        kuleKatlari[5] = new SiberKat
        {
            kelimeler = new SiberKelime[] {
                new SiberKelime { ipucu = "Depolanan Bilgi", kelime = "VERI" },
                new SiberKelime { ipucu = "Veri Tabani Sorgusu", kelime = "SQL" },
                new SiberKelime { ipucu = "Veri Tablosu", kelime = "TABLO" }
            },
            katAnaSifresi = "DATABASE",
            anaSifreIpucu = "Veri Tabani Sistemi"
        };

        // Kat 7
        kuleKatlari[6] = new SiberKat
        {
            kelimeler = new SiberKelime[] {
                new SiberKelime { ipucu = "Phishing Girisimi", kelime = "OLTA" },
                new SiberKelime { ipucu = "E-Posta Adresi", kelime = "MAIL" },
                new SiberKelime { ipucu = "Tuzak Yontemi", kelime = "YEM" }
            },
            katAnaSifresi = "PHISHING",
            anaSifreIpucu = "Oltalama Saldirisi"
        };

        // Kat 8
        kuleKatlari[7] = new SiberKat
        {
            kelimeler = new SiberKelime[] {
                new SiberKelime { ipucu = "Tek Yonlu Fonksiyon", kelime = "HASH" },
                new SiberKelime { ipucu = "Simetrik Sifreleme", kelime = "AES" },
                new SiberKelime { ipucu = "Asimetrik Sifreleme", kelime = "RSA" }
            },
            katAnaSifresi = "CRYPTO",
            anaSifreIpucu = "Kriptografi Bilimi"
        };

        // Kat 9
        kuleKatlari[8] = new SiberKat
        {
            kelimeler = new SiberKelime[] {
                new SiberKelime { ipucu = "Sistem Acigi / Hata", kelime = "BUG" },
                new SiberKelime { ipucu = "Guvenlik Yamasi", kelime = "PATCH" },
                new SiberKelime { ipucu = "Baslangic Noktasi", kelime = "ZERO" }
            },
            katAnaSifresi = "EXPLOIT",
            anaSifreIpucu = "Acik Kullanma Kodu"
        };

        // Kat 10
        kuleKatlari[9] = new SiberKat
        {
            kelimeler = new SiberKelime[] {
                new SiberKelime { ipucu = "En Yetkili Kullanici", kelime = "ROOT" },
                new SiberKelime { ipucu = "Erisim Anahtari", kelime = "TOKEN" },
                new SiberKelime { ipucu = "Yonetici Hesabi", kelime = "ADMIN" }
            },
            katAnaSifresi = "MAINFRAME",
            anaSifreIpucu = "Merkezi Ana Sunucu"
        };
    }
}