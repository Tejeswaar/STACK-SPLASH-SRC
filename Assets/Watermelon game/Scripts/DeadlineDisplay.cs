using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeadlineDisplay : MonoBehaviour
{
    [Header(" Elements ")]
    [SerializeField] private GameObject deadLine;
    [SerializeField] private Transform fruitsParent;
    // Start is called before the first frame update
    private void Awake()
    {
        GameManager.onGameStateChanged += GameStateChangedCallBack;
    }

    private void OnDestroy()
    {

        GameManager.onGameStateChanged -= GameStateChangedCallBack;
        
    }
    void Start()
    {
       
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void GameStateChangedCallBack(GameState gameState)
    {
        if (gameState == GameState.Game)
            StartCheckingForNearByFruits();
        else 
            StopCheckingForNearByFruits() ;

    }
    private void StartCheckingForNearByFruits()
    {
        StartCoroutine(CheckForTheNearbyFruitsCoroutine());
    }
    private void StopCheckingForNearByFruits()
    {
        HideDeadLine();
        StopCoroutine(CheckForTheNearbyFruitsCoroutine());

    }

    IEnumerator CheckForTheNearbyFruitsCoroutine()
    {
        while (true)
        {
            bool fountNearByFruit = false;

            for (int i = 0; i < fruitsParent.childCount ; i++)
            {
                if(!fruitsParent.GetChild(i).GetComponent<Fruit>().HasCollided())
                {
                    continue;
                }

                float distance = Mathf.Abs(fruitsParent.GetChild(i).position.y - deadLine.transform.position.y);

                if(distance <= 1)
                {
                    ShowDeadline();
                    fountNearByFruit = true;
                    break;
                }
            }
            if (!fountNearByFruit)
               HideDeadLine() ;

            yield return new WaitForSeconds(1);
        }

    }

    private void ShowDeadline() => deadLine.SetActive(true);
    
    private void HideDeadLine() => deadLine.SetActive(false);   
   
}
