using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class DroneCargo : MonoBehaviour
{
    [SerializeField] private int maxCargo = 5;

    [SerializeField] private TMP_Text cargoText;
    [SerializeField] private TMP_Text crystalText;
    [SerializeField] private TMP_Text scoreText;

    private int currentCargo;
    private int totalCrystals;
    private int score;

    private void Start()
    {
        UpdateUI();
    }

    public bool TryAddCrystal()
    {
        if (currentCargo >= maxCargo)
        {
            Debug.Log("Багаж заполнен");
            return false;
        }

        currentCargo++;
        totalCrystals++;

        UpdateUI();
        return true;
    }

    public void DepositCargo()
    {
        if (currentCargo <= 0)
            return;

        score += currentCargo;
        currentCargo = 0;

        SoundManager.Instance.PlayCrystalUnload();

        UpdateUI();
    }

    private void UpdateUI()
    {
        cargoText.text = $"Багаж: {currentCargo} / {maxCargo}";
        crystalText.text = $"Кристаллы: {totalCrystals}";
        scoreText.text = $"Очки: {score}";
    }
}