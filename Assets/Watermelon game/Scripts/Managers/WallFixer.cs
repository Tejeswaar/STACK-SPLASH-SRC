using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WallFixer : MonoBehaviour
{
    [Header(" Elements ")]
    [SerializeField] private Transform rightWall;
    [SerializeField] private Transform leftWall;
    // Start is called before the first frame update
    void Start()
    {
        float acpectRatio = (float)Screen.height / Screen.width;
        //Debug.Log("the recorded bool" +  acpectRatio);

        Camera mainCamera = Camera.main;

        float halfHorizontalFov = mainCamera.orthographicSize / acpectRatio;
        Debug.Log("the width is "  + halfHorizontalFov);  

        rightWall.transform.position = new Vector3(halfHorizontalFov+ .5f, 0, 0);
        leftWall.transform.position = -rightWall.transform.position; 
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
