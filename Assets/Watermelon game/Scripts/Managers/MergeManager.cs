using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class MergeManager : MonoBehaviour
{
    [Header(" Settings ")]
    Fruit lastSender;

    [Header(" Actions ")]
    public static Action<FruitType, Vector2> onMergeProcessed;
    // Start is called before the first frame update
    void Awake()
    {
        Fruit.onCollisionWithFruit += CollisionBetweenFruitsCallBack;
    }

    private void OnDestroy()
    {
        Fruit.onCollisionWithFruit -= CollisionBetweenFruitsCallBack;
    }

    private void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void CollisionBetweenFruitsCallBack(Fruit sender , Fruit otherFruit)
    {
        if (lastSender != null) return;
        lastSender = sender;

        ProcessMerge(sender, otherFruit);

        Debug.Log("Collision detected by " + sender.name);
    }

    private void ProcessMerge(Fruit sender , Fruit otherFurit)
    {
        FruitType mergeFuritType = sender.GetFruitType();
        mergeFuritType += 1;

        Vector2 furitSpawnPos = (sender.transform.position + otherFurit.transform.position) / 2;
        sender.Merge();
        otherFurit.Merge();

        StartCoroutine(ResetLastSenderCoroutine());

        onMergeProcessed?.Invoke(mergeFuritType , furitSpawnPos);
    }

    IEnumerator ResetLastSenderCoroutine()
    {
        yield return new WaitForEndOfFrame();
        lastSender = null;  
    }
}
