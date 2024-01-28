using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    [SerializeField] private float GameTimeInSeconds;
    [SerializeField] private TextMeshProUGUI UITime;

    private static GameManager instance;
    private float remainingTime;
    private bool timerOn = false;

    /// <summary>
    /// Score increment related to an object when it's broken
    /// </summary>
    [Tooltip("Score increment related to an object when it's broken")]
    public int ScoreFactorForRupture { get; private set; } = 10;

    public static GameManager Instance
    { get { return instance; } }

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(this);
            return;
        }

        instance = this;

        //Set timer
        timerOn = true;
        remainingTime = GameTimeInSeconds;
    }

    private void Update()
    {
        //Check timer
        if (timerOn)
        {
            if(remainingTime > 0)
            {
                //Update timer and UI
                remainingTime -= Time.deltaTime;
                if (UITime != null)
                {
                    float minutes = Mathf.FloorToInt(remainingTime / 60);
                    float seconds = Mathf.FloorToInt(remainingTime % 60);
                    UITime.text = string.Format("{0:00}:{1:00}", minutes, seconds);
                }
            } else
            {
                remainingTime = 0;
                timerOn = false;
                //Time ended: you loose
                Loose();
            }            
        }
    }

    public void Win()
    {
        //hai fatto abbastanza punti in tempo
    }

    public void Loose()
    {
        //è scaduto il tempo
    }
}
