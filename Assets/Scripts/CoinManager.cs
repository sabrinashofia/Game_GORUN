using UnityEngine;

public class CoinManager : MonoBehaviour
{
    public static CoinManager Instance;

    private void Awake()
    {
        Instance = this;
    }

    public void CollectAllCoins(Transform player)
    {
        GameObject[] allCoins = GameObject.FindGameObjectsWithTag("Coin");

        foreach (GameObject coinObj in allCoins)
        {
            CollectableRotate coin = coinObj.GetComponent<CollectableRotate>();
            if (coin != null)
            {
                coin.SetTarget(player, 10f); 
            }
        }
    }
}
