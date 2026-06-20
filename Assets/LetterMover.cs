using UnityEngine;
using TMPro;
#if UNITY_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class LetterMover : MonoBehaviour
{
    public float speed = 300f;
    string benimHarfim;

    // ScoreManager referansı: her karede GameObject.Find çağırmak yerine bir kez bulup saklıyoruz
    private ScoreManager sm;

    // Patlama efekti için Inspector'da bir kutu açıyoruz
    public GameObject patlamaEfektiPrefab;

    // --- YENİ: Harfin Sahibi ---
    public int ownerPlayer = 1; // 1 = Sol Oyuncu (P1), 2 = Sağ Oyuncu (P2)

    void Start()
    {
        GameObject smObj = GameObject.Find("ScoreManager");
        if (smObj != null) sm = smObj.GetComponent<ScoreManager>();
        if (sm != null)
        {
            speed = (ownerPlayer == 1) ? sm.oyunHizi1 : sm.oyunHizi2;
        }
        
        string player1Keys = "QWERTASDFGZXCVB";
        string player2Keys = "YUIOPHJKLNMĞÜŞİÖÇ";
        string secilecekAlfabe = (ownerPlayer == 1) ? player1Keys : player2Keys;

        int rastgeleSayi = Random.Range(0, secilecekAlfabe.Length);
        benimHarfim = secilecekAlfabe[rastgeleSayi].ToString();

        TextMeshProUGUI textBileseni = GetComponent<TextMeshProUGUI>();
        textBileseni.text = benimHarfim;

        // Rastgele Renk Atama
        textBileseni.color = new Color(Random.value, Random.value, Random.value);
    }

    void Update()
    {
        // ScoreManager referansı henüz bulunamadıysa (sahne yükleme sırası vb.) bir kez daha dene;
        // bulunduktan sonra artık her karede arama yapılmaz
        if (sm == null)
        {
            GameObject smObj = GameObject.Find("ScoreManager");
            if (smObj != null) sm = smObj.GetComponent<ScoreManager>();
        }

        // Sabotaj veya Kat Geçiş aşamalarında harfler donsun ve tuş basımları algılanmasın
        if (sm != null)
        {
            if (sm.SabotajAktifMi()) return;
            bool isTransitioning = (ownerPlayer == 1) ? sm.isTransitioning1 : sm.isTransitioning2;
            if (isTransitioning) return;
        }

        transform.localPosition += Vector3.down * speed * Time.deltaTime;

        // 1. HARF KAÇARSA (AŞAĞI DEĞERSE)
        if (transform.localPosition.y < -400f)
        {
            // Kaçan harf o an gerekli bir harfse (kelimenin/ana şifrenin parçası, henüz toplanmamış) ceza uygula
            if (sm != null)
            {
                sm.DusenHarfiIsle(benimHarfim[0], ownerPlayer);
            }
            Destroy(gameObject);
        }

        // 2. HARFE BASILIRSA (PATLATILIRSA)
        bool isKeyPressed = false;

        // Yeni Input System kontrolü (Eğer aktifse)
#if UNITY_INPUT_SYSTEM
        if (Keyboard.current != null)
        {
            try
            {
                string keyName = benimHarfim.ToUpperInvariant();
                Key targetKey = (Key)System.Enum.Parse(typeof(Key), keyName);
                if (Keyboard.current[targetKey].wasPressedThisFrame)
                {
                    isKeyPressed = true;
                }
            }
            catch (System.Exception) {}
        }
#endif

        // Eski Input Manager kontrolü (Geriye dönük uyumluluk ve garanti olması için)
        if (!isKeyPressed)
        {
            try
            {
                string keyName = benimHarfim.ToUpperInvariant();
                KeyCode targetKeyCode = (KeyCode)System.Enum.Parse(typeof(KeyCode), keyName);
                if (Input.GetKeyDown(targetKeyCode))
                {
                    isKeyPressed = true;
                }
            }
            catch (System.Exception) {}
        }

        if (isKeyPressed)
        {
            if (sm != null)
            {
                // Hangi oyuncunun tuşu bastığını bul
                int keyOwner = sm.GetPlayerForKey(benimHarfim[0]);
                
                // Sadece bu harfin sahibi olan oyuncu tuşa bastıysa yok et!
                if (keyOwner == ownerPlayer)
                {
                    char vurulanHarf = benimHarfim[0];
                    sm.HarfDogrula(vurulanHarf, ownerPlayer);

                    // Efekti yarat
                    if (patlamaEfektiPrefab != null)
                    {
                        Instantiate(patlamaEfektiPrefab, transform.position, Quaternion.identity);
                    }

                    gameObject.SetActive(false); // Harfi anında görünmez yap ve devre dışı bırak
                    Destroy(gameObject);         // Sonra sistemden tamamen sil
                }
            }
        }
    }
}
