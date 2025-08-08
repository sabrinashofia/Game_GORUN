using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CollectCoin : MonoBehaviour
{
    [SerializeField] AudioSource coin;

    void OnTriggerEnter(Collider other)
    {
        coin.Play();
        MasterInfo.CoinCount += 1;
        this.gameObject.SetActive(false);
    }
}
