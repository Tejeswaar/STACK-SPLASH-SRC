using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEditor;
using UnityEngine;
using System;

using Random = UnityEngine.Random;

public class FruitManager : MonoBehaviour
{
    public static FruitManager instance;


    [Header(" Elements ")]
    [SerializeField] private SkinDataSO skinData;
    [SerializeField] private Transform fruitsParent;
    [SerializeField] private LineRenderer fruitSpawnLine;
    private Fruit CurrentFruit;

    [Header(" Settings ")]
    [SerializeField] private float fruitYspawnPos;
    [SerializeField] private float fruitFallDelay;
    private bool CanControl;
    private bool IsControlling;

    [Header(" Next Fruit Settings ")]
    private int nextFruitIndex;


    [Header(" Debug ")]
    [SerializeField] private bool EnableGizoms;


    [Header(" Actions ")]
    public static Action onNextFruitIndexSet;

    private void Awake()
    {
        if (instance == null) 
            instance = this;
        else 
            Destroy(gameObject);


        MergeManager.onMergeProcessed += MergeProcessedCallback;

        ShopManager.onSkinSelected += SkinSelectedCallBack;
    }

    private void OnDestroy()
    {
        MergeManager.onMergeProcessed -= MergeProcessedCallback;
        ShopManager.onSkinSelected -= SkinSelectedCallBack;
    }
    // Start is called before the first frame update
    void Start()
    {
        SetnextFruitIndex();

        HideLine();
        CanControl = true;   


    }

    // Update is called once per frame
    void Update()
    {
        if (!GameManager.instance.IsGameState())//GetGameState() != GameState.Game
            return;

       if (CanControl)

            ManagePlayerInput();
       
            
    }

    private void SkinSelectedCallBack(SkinDataSO skinDataSO)
    {
        skinData = skinDataSO;
    }

    private void ManagePlayerInput()
    {
      if(Input.GetMouseButtonDown(0))
        {
            MouseDownCallBack();
        }

      else if(Input.GetMouseButton(0))
        {
            if (IsControlling) 

                MouseDragcallback();
            else
           
                MouseDownCallBack();
            
        }

        else if (Input.GetMouseButtonUp(0) && IsControlling) 
        {
            MouseUpCallBack();
        }
       
    }
    private void MouseDownCallBack()
    {
        if (!IsClickDetected())
            return;
        DisplayLine();
        PlaceLineAtClickedPosition();
        SpawnFurit();

        IsControlling = true;   
    } 

    private bool IsClickDetected()
    {
        Vector2 mousePos = Input.mousePosition;

        return mousePos.y > Screen.height / 4;


        //Debug.Log("Mouse Y Pos" +  mousePos.y);
        //return true;
    }

    private void MouseDragcallback()
    {
        PlaceLineAtClickedPosition();
        CurrentFruit.MoveTo(new Vector2 (GetSpawnPosition().x , fruitYspawnPos));
    }

    private void MouseUpCallBack()
    {
        HideLine();

        if(CurrentFruit != null)
        CurrentFruit.EnablePhysics();

        CanControl = false;//if it works dont touch it 
        StartControlTimer();
        IsControlling = false;
    }


    private void PlaceLineAtClickedPosition()
    {
        fruitSpawnLine.SetPosition(0, GetSpawnPosition());
        fruitSpawnLine.SetPosition(1, GetSpawnPosition() + Vector2.down * 15);
    }

    private Vector2 GetClickedWorldPosition()
    {
        return Camera.main.ScreenToWorldPoint(Input.mousePosition);
    }

    private Vector2 GetSpawnPosition()
    {
        Vector2 ClickedWorldPosition = GetClickedWorldPosition();
        ClickedWorldPosition.y = fruitYspawnPos;
        return ClickedWorldPosition;
    }
    
    private void SpawnFurit()
    {
        Vector2 SpawnPosition = GetSpawnPosition();
        Fruit FruitToInstantiate = skinData.GetSpawnablePrefabs()[nextFruitIndex];

        CurrentFruit = Instantiate(FruitToInstantiate , SpawnPosition, Quaternion.identity,fruitsParent);

        SetnextFruitIndex();
    }

    private void SetnextFruitIndex()
    {
        nextFruitIndex = UnityEngine.Random.Range(0, skinData.GetSpawnablePrefabs().Length);
        onNextFruitIndexSet?.Invoke();
    }

    public string GetNextFruitName()
    {
        return skinData.GetSpawnablePrefabs()[nextFruitIndex].name;
    }

    public Sprite GetNextFruitSprite()
    {
       return skinData.GetSpawnablePrefabs()[nextFruitIndex].GetSprite();
    }

    public Fruit[] GetSamllFruits()
    {
        List<Fruit> smallFruits = new List<Fruit>();

        for (int i = 0; i < fruitsParent.childCount; i++)
        {
            Fruit fruit = fruitsParent.GetChild(i).GetComponent<Fruit>();   

            //FruitType fruitType = fruit.GetFruitType();

            int fruitTyprInt = (int)(fruit.GetFruitType());

            if( fruitTyprInt < 3 )
                smallFruits.Add(fruit);

            //if(fruitType == FruitType.Blueberry || fruitType == FruitType.Cherry )
            //    smallFruits.Add( fruit );   
        }
        return smallFruits.ToArray();   

    }

    private void HideLine()
    {
        fruitSpawnLine.enabled = false;
    }

    private void DisplayLine()
    {
        fruitSpawnLine.enabled = true;
    }

    private void StartControlTimer()
    {
        Invoke("StopControlTimer", fruitFallDelay);//fu n function cant even ignor white spaces 
    }
     
    private void StopControlTimer()
    {
        CanControl = true;
    }

    private void MergeProcessedCallback(FruitType fruitType , Vector2 spawnPosition)
    {
        for (int i = 0; i < skinData.GetObjectPrefabs().Length; i++) // error solved i used input par to count which indeed has 2 prefabs 
        {
            if(skinData.GetObjectPrefabs()[i].GetFruitType() == fruitType)
            {
                SpawnMergedFruit(skinData.GetObjectPrefabs()[i], spawnPosition);
                break;
            }
        }
    }
    private void SpawnMergedFruit(Fruit fruit, Vector2 spawnPosition)
    {
       Fruit fruitInstance =  Instantiate(fruit, spawnPosition, Quaternion.identity , fruitsParent);
        fruitInstance.EnablePhysics();
    }

    //---------------------------------------------------------------------------------------------------------
#if UNITY_EDITOR//this only belongs to me, not to that gulab jamun who is playing the game 
    private void OnDrawGizmos()
    {
        if (!EnableGizoms)//if i am not enabled Gizmos it retuns false i.e true And it retuns (return)i.e 1;
            return; 

        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(new Vector3(-50, fruitYspawnPos, 0), new Vector3(50, fruitYspawnPos, 1));

    }
#endif
}
