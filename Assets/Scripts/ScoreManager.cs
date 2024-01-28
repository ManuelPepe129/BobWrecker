using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{      
    public int CurrrentScore { get; private set; }

    public void IncrementScore(int score)
    {
        CurrrentScore += score;
        GameManager.Instance.UIScore.text = $"Score: {CurrrentScore}";

        if (CurrrentScore >= GameManager.Instance.ScoreToWin)
        {
            GameManager.Instance.Win();
        }
    }
}
