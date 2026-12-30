using System.Collections;
using UnityEngine;
using UnityEngine.UI;

[System.Serializable]
public class BestScoreData
{
    public int score = 0;
}

public class Scores : MonoBehaviour
{
    public SquareTextureData squareTextureData;
    public Text scoreText;
    private bool newBestScore = false;
    private BestScoreData bestScoreData = new BestScoreData();
    private int currentScore;

    private string bestScoreKey = "BestScoreData";

    private void Awake()
    {
        if (BinaryDataStream.Exist(bestScoreKey))
        {
            StartCoroutine(ReadDataFileRoutine());
        }
    }

    private void OnEnable()
    {
        GameEvents.AddScores += AddScores;
        GameEvents.GameOver += SaveBestScores;
    }

    private void OnDisable()
    {
        GameEvents.AddScores -= AddScores;
        GameEvents.GameOver -= SaveBestScores;
    }

    private void Start()
    {
        currentScore = 0;
        newBestScore = false;
        squareTextureData.SetStartColor();
        UpdateScoreText();
    }

    private void AddScores(int scores)
    {
        currentScore += scores;
        if(currentScore > bestScoreData.score)
        {
            newBestScore = true;
            bestScoreData.score = currentScore;
        }

        UpdateSquareColor();
        
        GameEvents.UpdateBestScoreBar(currentScore, bestScoreData.score);

        UpdateScoreText();
    }

    private void UpdateSquareColor()
    {
        if(GameEvents.UpdateSquareColor != null && currentScore >= squareTextureData.thresholdValue)
        {
            squareTextureData.UpdateColor(currentScore);
            GameEvents.UpdateSquareColor(squareTextureData.currentColor);
        }
    }

    private void UpdateScoreText()
    {
        scoreText.text = currentScore.ToString();
    }

    private void SaveBestScores(bool newBestScores)
    {
        BinaryDataStream.Save<BestScoreData>(bestScoreData, bestScoreKey);
    }

    private IEnumerator ReadDataFileRoutine()
    {
        bestScoreData = BinaryDataStream.Read<BestScoreData>(bestScoreKey);
        
        yield return new WaitForEndOfFrame();

        GameEvents.UpdateBestScoreBar(currentScore, bestScoreData.score); 
    }


}
