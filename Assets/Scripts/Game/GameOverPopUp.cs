using UnityEditor.SceneManagement;
using UnityEngine;

public class GameOverPopUp : MonoBehaviour
{
    public GameObject gameOverPopUp;
    public GameObject losePopup;
    public GameObject newBestScorePopUp;

    private void Start()
    {
        gameOverPopUp.SetActive(false);
    }

    private void OnEnable()
    {
        GameEvents.GameOver += OnGameOver;
    }

    private void OnDisable()
    {
        GameEvents.GameOver -= OnGameOver;
    }

    private void OnGameOver(bool newBestScore)
    {
        gameOverPopUp.SetActive(true);
        losePopup.SetActive(false);
        newBestScorePopUp.SetActive(true);
    }

}
