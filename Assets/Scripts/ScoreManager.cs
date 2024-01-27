using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    [SerializeField] int scoreToWin = 1000;
    [SerializeField] TextMeshProUGUI textMeshPro;

    public int CurrrentScore { get; private set; }

    public void IncrementScore(int score)
    {
        CurrrentScore += score;
        textMeshPro.text = $"Score: {CurrrentScore}";

        if (CurrrentScore >= scoreToWin )
        {
            GameManager.Instance.Win();
        }
    }
}
