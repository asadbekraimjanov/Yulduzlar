using UnityEngine;

public class GroundHit : MonoBehaviour
{
    public GameManager gameManager; // Inspector orqali drag-drop

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Star"))
        {
            Destroy(collision.gameObject); // Starni yo‘q qilamiz
            gameManager.LoseLife();        // Jonni kamaytiramiz
        }
    }
}
