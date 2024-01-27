using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    private static GameManager instance;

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
    }

    public void Win()
    {

    }

    public void Loose()
    {

    }
}
