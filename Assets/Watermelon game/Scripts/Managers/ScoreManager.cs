using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    [Header(" Elements ")]
    [SerializeField] private TextMeshProUGUI gameScoreText;
    [SerializeField] private TextMeshProUGUI menuBestScoreText;
    [Header(" Settings ")]
    [SerializeField] private float ScoreMultiplier;
    private int score;
    private int bestScore;
    [Header(" Data ")]
    private const string bestScoreKey = "bestScoreKey";

    private void Awake()
    {
        LoadData();

        MergeManager.onMergeProcessed += MergeProcessedCallBack;

        GameManager.onGameStateChanged += GameStateChangedCallBack;
    }

    private void OnDestroy()
    {
        MergeManager.onMergeProcessed -= MergeProcessedCallBack;

        GameManager.onGameStateChanged -= GameStateChangedCallBack;
    }
    // Start is called before the first frame update
    void Start()
    {
        UpdateScoreText();
        UpdateBestScoreText();
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void GameStateChangedCallBack(GameState gameState)
    {
        switch (gameState)
        {
            case GameState.Gameover:
                Debug.Log($"Game state changed to: {gameState}");
                CalculateBestScore(); break;
        }

    }

    private void MergeProcessedCallBack(FruitType fruitType , Vector2 unused)
    {
        int scoreToAdd = (int)fruitType;
        score += (int)(scoreToAdd * ScoreMultiplier);
        UpdateScoreText();
    }


    private void UpdateScoreText()
    {
        gameScoreText.text = score.ToString();

    }

    private void UpdateBestScoreText()
    {
        menuBestScoreText.text = bestScore.ToString();
    }


    private void CalculateBestScore()
    {
        if(score > bestScore)
        {
            bestScore = score;
            saveData();
        }
       
    }

    private void LoadData()
    {
        bestScore = PlayerPrefs.GetInt(bestScoreKey);
    }

    private void saveData()
    {
        PlayerPrefs.SetInt(bestScoreKey,bestScore);
    }
}
