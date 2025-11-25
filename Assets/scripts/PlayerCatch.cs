using UnityEngine;

public class PlayerCatch : MonoBehaviour
{
    private GameManager gameManager;

    void Start()
    {
        // eski usul:
        // gameManager = FindObjectOfType<GameManager>();

        // yangi tavsiya qilingan usul:
        gameManager = GameManager.FindFirstObjectByType<GameManager>();

        if (gameManager == null)
            Debug.LogError("GameManager topilmadi!");
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Star"))
        {
            Destroy(collision.gameObject); // Yulduz yo‘q bo‘ladi
            Debug.Log("Yulduz ushladi!");

            if (gameManager != null)
                gameManager.AddScore(1); // Ball qo‘shamiz
        }
    }
}
