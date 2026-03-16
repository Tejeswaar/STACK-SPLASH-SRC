using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine;
using System;


public class PowerupManager : MonoBehaviour
{
    [Header(" Elements ")]
    [SerializeField] private Button blastButton;
    [Header(" Settings ")]
    [SerializeField] private int blastPrice;

    private void Awake()
    {
        CoinManager.onCoinsUpdated += CoinsUpdatedCallBack;
    }

    private void OnDestroy()
    {
        CoinManager.onCoinsUpdated -= CoinsUpdatedCallBack;
    }

    public void BlastButtonCallBack()
    {
        Debug.Log("Blast!!!!");

        Fruit[] smallFruits = FruitManager.instance.GetSamllFruits();

        if(smallFruits.Length <= 0)
            return;

        for(int i = 0; i < smallFruits.Length; i++)
        {
            smallFruits[i].Merge();
        }

        //reduse the coins from invo
        CoinManager.instance.AddCoins(-blastPrice);


    }

    private void ManageBlastButtonInteractability()
    {
        bool canBlast = CoinManager.instance.CanPurchase(blastPrice);

        blastButton.interactable = canBlast;
    }


    private void CoinsUpdatedCallBack()
    {
        ManageBlastButtonInteractability();
    }
}
