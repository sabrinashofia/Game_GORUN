using UnityEngine;

public class CoinMagnet : MonoBehaviour
{
    private bool isMoving = false;
    private Vector3 target;
    private float speed;

    public void StartMovingTowards(Vector3 targetPos, float pullSpeed)
    {
        target = targetPos;
        speed = pullSpeed;
        isMoving = true;
    }

    void Update()
    {
        if (isMoving)
        {
            transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);
            if (Vector3.Distance(transform.position, target) < 0.1f)
            {
                isMoving = false;
                // Tambahkan poin ke pemain di sini (misal: GameManager.Instance.AddScore(1))
                Destroy(gameObject); // Koin hilang setelah sampai
            }
        }
    }
}
