using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverUI : MonoBehaviour
{
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private TMP_Text gameOverText;
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject gamePanel;

    private void Awake()
    {
        Debug.Log("GameOverUI Awake: скрываю панель");
        gameOverPanel.SetActive(false);
        Time.timeScale = 1f;
    }

    public void ShowTimeOver()
    {
        ShowGameOver("Время вышло!");
    }

    public void ShowDroneBroken()
    {
        ShowGameOver("Дрон сломан!");
    }
    private void ShowGameOver(string message)
    {
        Debug.Log("ПОКАЗЫВАЮ GAME OVER: " + message);
        gameOverPanel.SetActive(true);
        gameOverText.text = message;
        Time.timeScale = 0f;
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f;

        MainMenuUI.restartGame = true;

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
    public void GoToMainMenu()
    {
        Time.timeScale = 1f;

        MainMenuUI.restartGame = false;

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}