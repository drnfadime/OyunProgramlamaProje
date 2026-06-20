using UnityEngine;

public class Spawner : MonoBehaviour
{
    public GameObject letterPrefab; // Üretilecek harf kalıbı buraya gelecek
    public float spawnRate = 1.5f;  // Temel spawn sıklığı (1. kat için)
    public float katBasiHizlanmaMiktari = 0.15f; // Kat başına spawn süresindeki kısalma (saniye)
    public float minSpawnRate = 0.4f; // En fazla ne kadar sık düşebilir (sınır)

    // --- YENİ: İki Kişilik Ekran Bölme ---
    public int spawnerOwner = 1;    // Hangi oyuncuya ait? (1 = P1 Sol, 2 = P2 Sağ)
    public float minX = -350f;      // Bu spawner için harflerin düşeceği sol sınır
    public float maxX = -50f;       // Bu spawner için harflerin düşeceği sağ sınır

    private float timer = 0f;
    private ScoreManager scoreManager;

    void Start()
    {
        // ScoreManager referansını bul
        GameObject smObj = GameObject.Find("ScoreManager");
        if (smObj != null)
        {
            scoreManager = smObj.GetComponent<ScoreManager>();
        }

        // --- YENİ: Otomatik Şerit Sınırlarını Ayarla ---
        if (spawnerOwner == 1)
        {
            minX = -350f;
            maxX = -50f;
        }
        else if (spawnerOwner == 2)
        {
            minX = 50f;
            maxX = 350f;
        }

        timer = 0f;
    }

    void Update()
    {
        // Oyun duraklatılmışsa veya scoreManager bulunamadıysa harf üretme
        if (Time.timeScale == 0f || scoreManager == null) return;

        // --- YENİ: Oyuncu geçiş veya can durumu kontrolü ---
        bool isTransitioning = (spawnerOwner == 1) ? scoreManager.isTransitioning1 : scoreManager.isTransitioning2;
        if (isTransitioning) return;

        int playerCan = (spawnerOwner == 1) ? scoreManager.GetPlayerCan(1) : scoreManager.GetPlayerCan(2);
        if (playerCan <= 0) return;

        timer += Time.deltaTime;

        // Mevcut kata göre dinamik spawn aralığını hesapla
        float dinamikSpawnAraligi = spawnRate;
        int playerKatIndex = (spawnerOwner == 1) ? scoreManager.mevcutKatIndex1 : scoreManager.mevcutKatIndex2;
        dinamikSpawnAraligi = Mathf.Max(minSpawnRate, spawnRate - (playerKatIndex * katBasiHizlanmaMiktari));

        if (timer >= dinamikSpawnAraligi)
        {
            SpawnLetter();
            timer = 0f;
        }
    }

    void SpawnLetter()
    {
        // Belirlenen X aralığında rastgele bir X noktası seç
        float randomX = Random.Range(minX, maxX);
        Vector3 spawnPos = new Vector3(randomX, 500f, 0f);

        // Harfi oluştur ve Canvas'ın içine (bu objenin altına) yerleştir
        GameObject newLetter = Instantiate(letterPrefab, transform);
        newLetter.transform.localPosition = spawnPos;

        // Harfe hangi oyuncuya ait olduğunu ata
        LetterMover mover = newLetter.GetComponent<LetterMover>();
        if (mover != null)
        {
            mover.ownerPlayer = spawnerOwner;
        }
    }
}