using UnityEngine;

public class StarSpawner : MonoBehaviour
{
    public GameObject starPrefab;
    public float spawnInterval = 1.5f;      // boshlang‘ich interval
    public float minSpawnInterval = 0.7f;   // minimal interval
    public float speedUpPerScore = 0.1f;    // har 10 ballda interval kamayish
    public float starSpeedIncrease = 0.1f;  // minimal intervalga yetgandan keyin tezlik oshishi

    private float timer = 0f;
    private float halfWidth;
    private GameManager gameManager;

    void Start()
    {
        if (starPrefab != null)
        {
            SpriteRenderer sr = starPrefab.GetComponent<SpriteRenderer>();
            halfWidth = sr != null ? sr.bounds.size.x / 2f : 0.5f;
        }

        gameManager = GameManager.FindFirstObjectByType<GameManager>();
        if (gameManager == null)
            Debug.LogError("GameManager topilmadi!");
    }

    void Update()
    {
        timer += Time.deltaTime;

        if (gameManager != null)
        {
            // Spawn intervalni score asosida 1.5 → 0.7gacha kamaytirish
            float newInterval = 1.5f - (gameManager.score / 10f) * speedUpPerScore;
            spawnInterval = Mathf.Max(minSpawnInterval, newInterval);
        }

        if (timer >= spawnInterval)
        {
            SpawnStar();
            timer = 0f;
        }
    }

    void SpawnStar()
    {
        if (Camera.main == null || starPrefab == null) return;

        float zDistance = Mathf.Abs(Camera.main.transform.position.z - 0);
        if (zDistance < 0.1f) zDistance = 0.1f;

        Vector3 min = Camera.main.ViewportToWorldPoint(new Vector3(0, 1, zDistance));
        Vector3 max = Camera.main.ViewportToWorldPoint(new Vector3(1, 1, zDistance));

        float randomX = Random.Range(min.x + halfWidth, max.x - halfWidth);
        float spawnY = max.y + halfWidth;

        // Star yaratish
        GameObject star = Instantiate(starPrefab, new Vector3(randomX, spawnY, 0f), Quaternion.identity);

        // Minimal intervalga yetgandan keyin yulduz tezligini oshirish
        if (spawnInterval <= minSpawnInterval)
        {
            Rigidbody2D rb = star.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.linearVelocity = new Vector2(0, rb.linearVelocity.y - starSpeedIncrease); // pastga tushish tezligini oshirish
            }
        }
    }
}
