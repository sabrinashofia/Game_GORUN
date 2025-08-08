using UnityEngine;

public class Gift : MonoBehaviour
{
    public float PickupRadius = 5f;
    public float MagnetSpeed = 10f;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Collider[] coinsInRadius = Physics.OverlapSphere(transform.position, PickupRadius);

            foreach (Collider col in coinsInRadius)
            {
                CollectableRotate coin = col.GetComponent<CollectableRotate>();
                if (coin != null)
                {
                    coin.SetTarget(other.transform, MagnetSpeed);
                }
            }

            Destroy(gameObject); // Hapus gift setelah diambil
        }
    }
}
