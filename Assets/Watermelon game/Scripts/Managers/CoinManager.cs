using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using TMPro;

public class CoinManager : MonoBehaviour
{
    public static CoinManager instance;
    [Header(" Variables ")]
    private int coins;
    private const string coinsKey = "coins";
    [Header(" Actions ")]
    public static Action onCoinsUpdated;
    // Start is called before the first frame update

    private void Awake()
    {
        if (instance == null)
            instance = this;
        else
            Destroy(gameObject);

        LoadData();

        UpdateCoinTexts();


        MergeManager.onMergeProcessed += MergeProcessedCallBack;
    }

    private void OnDestroy()
    {
        MergeManager.onMergeProcessed -= MergeProcessedCallBack;
    }

    private void MergeProcessedCallBack(FruitType fruitType, Vector2 fruitSpawnPos)
    {
        int coinsToAdd = ((int)fruitType);
        AddCoins(coinsToAdd);
    }

    public void AddCoins(int amount)
    {
        coins += amount;

        coins = Mathf.Clamp(coins, 0, coins);

        SaveData();

        UpdateCoinTexts();
    }

    public bool CanPurchase(int price)
    {
        return coins >= price;  
    }

    private void UpdateCoinTexts() 
    {
        CoinText[] coinTexts =  Resources.FindObjectsOfTypeAll(typeof(CoinText)) as CoinText[];

        for (int i = 0; i < coinTexts.Length; i++)
        {
            coinTexts[i].UpdateText(coins.ToString());
        }

        onCoinsUpdated?.Invoke();

    }



    private void LoadData() => coins = PlayerPrefs.GetInt(coinsKey,0);


    private void SaveData() => PlayerPrefs.SetInt(coinsKey, coins);

}
