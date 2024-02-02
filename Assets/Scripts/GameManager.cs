using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [SerializeField] private float GameTimeInSeconds;
    [SerializeField] private TextMeshProUGUI UITime;
    [SerializeField] public TextMeshProUGUI UIScore;
    [SerializeField] private TextMeshProUGUI UIWin;
    [SerializeField] private TextMeshProUGUI UILoose;
    [SerializeField] private ScoreManager ScoreManager;
    [SerializeField] private AudioSource doorAudioSource;
    public int ScoreToWin { get; private set; } = 200;

    private static GameManager instance;
    private float remainingTime;
    private bool timerOn = false;
    private AudioSource timeAudioSource;

    /// <summary>
    /// Score increment related to an object when it's broken
    /// </summary>
    [Tooltip("Score increment related to an object when it's broken")]
    public int ScoreFactorForRupture { get; private set; } = 1;

    public static GameManager Instance
    {
        get { return instance; }
    }

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(this);
            return;
        }

        instance = this;
    }

    private void Start()
    {
        //Set timer
        timerOn = true;
        remainingTime = GameTimeInSeconds;
        timeAudioSource = GetComponent<AudioSource>();
    }

    private void Update()
    {
        //Check timer
        if (timerOn)
        {
            if (remainingTime > 0)
            {
                //Update timer and UI
                remainingTime -= Time.deltaTime;
                if (UITime != null)
                {
                    float minutes = Mathf.FloorToInt(remainingTime / 60);
                    float seconds = Mathf.FloorToInt(remainingTime % 60);
                    UITime.text = string.Format("{0:00}:{1:00}", minutes, seconds);
                }

                if (remainingTime <= 10f && timeAudioSource && !timeAudioSource.isPlaying)
                {
                    timeAudioSource.Play();
                    UITime.color = new Color(255, 40, 0);
                }
            }
            else
            {
                remainingTime = 0;
                timerOn = false;

                if (!doorAudioSource.isPlaying)
                {
                    doorAudioSource.Play();
                }

                if (ScoreManager.CurrrentScore >= ScoreToWin)
                {
                    Win();
                }
                else
                {
                    //Time ended: you loose
                    Loose();
                }
            }
        }

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Application.Quit();
        }
    }

    public void Win()
    {
        UIWin.gameObject.SetActive(true);
        UITime.gameObject.SetActive(false);
        UIScore.gameObject.SetActive(false);
        StartCoroutine(WaitBeforeMenu());
    }

    public void Loose()
    {
        UILoose.gameObject.SetActive(true);
        UITime.gameObject.SetActive(false);
        UIScore.gameObject.SetActive(false);
        StartCoroutine(WaitBeforeMenu());
    }

    IEnumerator WaitBeforeMenu()
    {
        yield return new WaitForSeconds(5);
        Cursor.lockState = CursorLockMode.Locked;
        SceneManager.LoadSceneAsync(0);
    }
}