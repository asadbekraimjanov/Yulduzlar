using UnityEngine;

public class PlayerMove : MonoBehaviour
{
    private GameManager gameManager;
    private float halfWidth;

    void Start()
    {
        gameManager = GameManager.FindFirstObjectByType<GameManager>();
        if (gameManager == null) Debug.LogError("GameManager topilmadi!");

        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        halfWidth = sr != null ? sr.bounds.size.x / 2f : 0.5f;
    }

    void LateUpdate()
    {
        if (gameManager != null && gameManager.IsGameOver()) return;
        if (Camera.main == null || !Camera.main.gameObject.activeInHierarchy) return;

        Vector3 mousePos = Input.mousePosition;
        float zDistance = Mathf.Abs(Camera.main.transform.position.z - transform.position.z);
        if (zDistance < 0.1f) zDistance = 0.1f;

        Vector3 worldPos = Camera.main.ScreenToWorldPoint(new Vector3(mousePos.x, mousePos.y, zDistance));

        Vector3 min = Camera.main.ViewportToWorldPoint(new Vector3(0, 0, zDistance));
        Vector3 max = Camera.main.ViewportToWorldPoint(new Vector3(1, 1, zDistance));

        float clampedX = Mathf.Clamp(worldPos.x, min.x + halfWidth, max.x - halfWidth);
        transform.position = new Vector3(clampedX, transform.position.y, transform.position.z);
    }
}
