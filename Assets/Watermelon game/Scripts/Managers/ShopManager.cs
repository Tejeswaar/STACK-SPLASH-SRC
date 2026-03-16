using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine.UI;
using UnityEngine;
using System;
using TMPro;

public class ShopManager : MonoBehaviour
{
    [Header(" Elements ")]
    [SerializeField] private SkinButton skinButtonPrefab;
    [SerializeField] private Transform skinButtonsParent;
    [SerializeField] private GameObject purchaseButton;
    [SerializeField] private TextMeshProUGUI SkinLabelText;
    [SerializeField] private TextMeshProUGUI skinPriceText;

    [Header(" Data ")]
    [SerializeField] private SkinDataSO[] skinDataSOs;
    private bool[] unlockedstates;
    private const string skinButtonKey = " SkinButton";
    private const string lastSelectedSkinKey = " LastSelecteSkin ";

    [Header(" Variables ")]
    private int lastSelectedSkin;

    [Header(" Actions ")]
    public static Action<SkinDataSO> onSkinSelected;
    private void Awake()
    {

        unlockedstates = new bool[skinDataSOs.Length];

        
    }

    // Start is called before the first frame update
    void Start()
    {
        Initialize();

        LoadData();


    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void PurchaseButtonCallBack()
    {
        CoinManager.instance.AddCoins(-skinDataSOs[lastSelectedSkin].GetPrice());
        //else unlock the skin 

        unlockedstates[lastSelectedSkin] = true;

        SaveData();
        //calling the event to hide the purchase button and to trigger the event 
        SkinButtonClickedCallBack(lastSelectedSkin);
    }
    private void Initialize()
    {
        purchaseButton.SetActive(false);//Hide the purchase button;

        for (int i = 0; i < skinDataSOs.Length; i++)
        {
           SkinButton skinButtonInstance = Instantiate(skinButtonPrefab, skinButtonsParent);
            skinButtonInstance.Configure(skinDataSOs[i].GetObjectPrefabs()[0].GetSprite());

            int j = i;
            skinButtonInstance.GetButton().onClick.AddListener(() => SkinButtonClickedCallBack(j));
        }
    }

    private void SkinButtonClickedCallBack(int skinButtonIndex , bool shouldSaveLastSkin = true)
    {
        // Debug.Log("skin button index " +  skinButtonIndex);
        lastSelectedSkin = skinButtonIndex;
        for (int i = 0;i < skinButtonsParent.childCount; i++)
        {
            SkinButton currentSkinButton = skinButtonsParent.GetChild(i).GetComponent<SkinButton>();
            if (i == skinButtonIndex)
                currentSkinButton.Select(); 
            else 
                currentSkinButton.Unselect();   
        }

        if (IsskinIsUnlocked(skinButtonIndex))
        {
            onSkinSelected?.Invoke(skinDataSOs[skinButtonIndex]);

            if (shouldSaveLastSkin)
            SaveLastSelectedSkin();
        }

        ManagePurchaseButtonVisibility(skinButtonIndex);

        UpdateSkinLabel(skinButtonIndex);
    }

    private void UpdateSkinLabel(int skinButtonIndex)
    {
        SkinLabelText.text = skinDataSOs[skinButtonIndex].GetName();
    }
    private void ManagePurchaseButtonVisibility(int skinButtonIndex)
    {
        bool canPurchase = CoinManager.instance.CanPurchase(skinDataSOs[skinButtonIndex].GetPrice());
        purchaseButton.GetComponent<Button>().interactable = canPurchase;
        
        purchaseButton.SetActive(!IsskinIsUnlocked(skinButtonIndex));

        skinPriceText.text = skinDataSOs[skinButtonIndex].GetPrice().ToString();
    }

    private bool IsskinIsUnlocked(int skinButtonIndex)
    {
        return unlockedstates[skinButtonIndex];
    }

    private void LoadData()
    {
        for (int i = 0; i < unlockedstates.Length ; i++)
        {
            int unlokedValue = PlayerPrefs.GetInt(skinButtonKey + i);

            if (i == 0)
                unlokedValue = 1;
            
            if(unlokedValue == 1)
                unlockedstates[i] = true;
            
        } 
        
        LoadLastSelectedSkin();
    }

    private void SaveData()
    {
        for (int i = 0; i < unlockedstates.Length; i++)
        {
            int unlokedValue = unlockedstates[i] ? 1 : 0;

            PlayerPrefs.SetInt(skinButtonKey + i, unlokedValue);

        }
    }

    private void LoadLastSelectedSkin()
    {
        int lastSelectedSkinIndex = PlayerPrefs.GetInt(lastSelectedSkinKey);
        SkinButtonClickedCallBack(lastSelectedSkinIndex , false);
    }
    private void SaveLastSelectedSkin()
    {
        PlayerPrefs.SetInt(lastSelectedSkinKey, lastSelectedSkin);
    }
}
