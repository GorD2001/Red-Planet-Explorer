using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GameTimer : MonoBehaviour
{
    [SerializeField] private float startTime = 60f;
    [SerializeField] private TMP_Text timerText;

    private float currentTime;
    private bool isTimerRunning = true;

    private void Start()
    {
        currentTime = startTime;
        UpdateTimerText();
    }

    private void Update()
    {
        if (!isTimerRunning)
            return;

        currentTime -= Time.deltaTime;

        if (currentTime <= 0)
        {
            currentTime = 0;
            isTimerRunning = false;

            FindObjectOfType<GameOverUI>().ShowTimeOver();
        }

        UpdateTimerText();
    }

    private void UpdateTimerText()
    {
        timerText.text = "Время: " + Mathf.CeilToInt(currentTime);
    }
}