using System.Collections;
using UnityEngine;

public class CollectableRotate : MonoBehaviour
{
    [SerializeField] int rotateSpeed = 100;
    public int value = 1; // Nilai coin

    private Transform targetPlayer = null;
    private float magnetSpeed = 10f;
    private bool isMovingToPlayer = false;

    private void Update()
    {
        // Animasi rotasi coin
        transform.Rotate(0, rotateSpeed * Time.deltaTime, 0);

        // Jika coin sedang ditarik ke player
        if (isMovingToPlayer && targetPlayer != null)
        {
            transform.position = Vector3.MoveTowards(transform.position, targetPlayer.position, magnetSpeed * Time.deltaTime);

            float distance = Vector3.Distance(transform.position, targetPlayer.position);
            if (distance < 0.5f)
            {
                if (PlayerMovement.Instance != null)
                {
                    PlayerMovement.Instance.AddScore(value);
                }
                Destroy(gameObject);
            }
        }
    }

    public void SetTarget(Transform player, float speed)
    {
        targetPlayer = player;
        magnetSpeed = speed;
        isMovingToPlayer = true;
    }
}
