using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro; 

public class MasterInfo : MonoBehaviour
{
    public static int CoinCount = 0;

    public static int HeartsCount = 0;

    [SerializeField] GameObject CoinDisplay;

    void Update()
    {
        // Mengakses komponen TMP_Text dari CoinDisplay dan mengatur teksnya
        CoinDisplay.GetComponent<TMP_Text>().text = "COINS: " + CoinCount;
    }
}
