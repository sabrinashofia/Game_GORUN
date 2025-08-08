using UnityEngine;

public class GiftMagnet : MonoBehaviour
{
    public float magnetRadius = 5f;
    public float pullSpeed = 5f;
    private bool isActivated = false;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !isActivated)
        {
            isActivated = true;
            AttractNearbyCoins();

            Destroy(gameObject);
        }
    }

    void AttractNearbyCoins()
    {
        Collider[] coins = Physics.OverlapSphere(transform.position, magnetRadius);
        foreach (Collider coin in coins)
        {
            if (coin.CompareTag("Coin"))
            {
                CoinMagnet cm = coin.GetComponent<CoinMagnet>();
                if (cm != null)
                {
                    cm.StartMovingTowards(transform.position, pullSpeed);
                }
            }
        }
    }
}
