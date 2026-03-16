using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

[RequireComponent(typeof(FruitManager))]
public class FruitManagerUI : MonoBehaviour
{


    [Header(" Elements ")]
    [SerializeField] private Image nextFruitImage;
    [SerializeField] private TextMeshProUGUI nextFruitText;
    private FruitManager fruitManager;
    // Start is called before the first frame update
    private void Awake()
    {
        FruitManager.onNextFruitIndexSet += UpdateNextFruitImage;
    }

    private void OnDestroy()
    {
        FruitManager.onNextFruitIndexSet -= UpdateNextFruitImage;
    }
    void Start()
    {
        //fruitManager = GetComponent<FruitManager>();
    }

    // Update is called once per frame
    //void Update()
    //{

    //    //nextFruitText.text = fruitManager.GetNextFruitName();
       
    //   // nextFruitText.text = FindObjectOfType<FruitManager>().GetNextFruitName();
    //}

    private void UpdateNextFruitImage()
    {
        if (fruitManager == null)
            fruitManager = GetComponent<FruitManager>();

        nextFruitImage.sprite = fruitManager.GetNextFruitSprite();
    }
}
