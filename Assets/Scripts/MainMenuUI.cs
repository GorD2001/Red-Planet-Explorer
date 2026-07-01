using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MainMenuUI : MonoBehaviour
{
    public static bool restartGame = false;
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject gamePanel;
    [SerializeField] private GameObject helpPanel;
    [SerializeField] private GameObject gameplayObjects;

    private void Start()
    {
        if (restartGame)
        {
            restartGame = false;

            mainMenuPanel.SetActive(false);
            helpPanel.SetActive(false);
            gamePanel.SetActive(true);
            gameplayObjects.SetActive(true);

            FindObjectOfType<MusicManager>().PlayGameMusic();

            return;
        }

        mainMenuPanel.SetActive(true);
        helpPanel.SetActive(false);
        gamePanel.SetActive(false);
        gameplayObjects.SetActive(false);

        FindObjectOfType<MusicManager>().PlayMenuMusic();
    }

    public void StartGame()
    {
        Time.timeScale = 1f;

        mainMenuPanel.SetActive(false);
        gamePanel.SetActive(true);
        gameplayObjects.SetActive(true);
        FindObjectOfType<MusicManager>().PlayGameMusic();
    }

    public void OpenHelp()
    {
        mainMenuPanel.SetActive(false);
        helpPanel.SetActive(true);
    }

    public void CloseHelp()
    {
        helpPanel.SetActive(false);
        mainMenuPanel.SetActive(true);
    }

    public void ExitGame()
    {
        Application.Quit();
        Debug.Log("Выход из игры");
    }
}