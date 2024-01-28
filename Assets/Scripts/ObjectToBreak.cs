using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectToBreak : MonoBehaviour
{
    [Tooltip("Affects increase of damage")]
    [SerializeField][Range(1,5)] int resistance;
    [Tooltip("Score you gain when damaging this object")]
    [SerializeField][Range(1, 50)] int scorePerObject;
    [Tooltip("To check if object is broken")]
    [SerializeField][Range(1, 100)] int maxDamage;
    [SerializeField] private float minImpact = 5f;

    [SerializeField] GameObject brokenObjectPrefab;
    [SerializeField] ParticleSystem smokeVfx;
    [SerializeField] AudioClip brokenAudioClip;
    [SerializeField] AudioClip collidedWithCatAudioClip;
    [SerializeField] AudioClip collidedWithObjectAudioClip;

    // TODO: audio clip for collision and for break

    public int currentDamage;
    AudioSource audioSource;
    Vector3 collisionPosition;
    bool broken = false;
    public ScoreManager ScoreManager { get; private set; }    

    private void Start()
    {
        currentDamage = 0;
        audioSource = GetComponent<AudioSource>();
        ScoreManager = FindObjectOfType<ScoreManager>();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (!broken)
        {
            CalculateDamage(collision);
            PlayAudio(collision);
            ManageDamage();
        }        
    }

    /// <summary>
    /// Calculate and apply damage according to collision force
    /// </summary>
    /// <param name="collision"></param>
    /// <returns></returns>
    private int CalculateDamage(Collision collision)
    {
        float impact = collision.impulse.magnitude;
        Debug.Log("Impact: " + impact);
        if (impact > minImpact) currentDamage += (int)((impact * 1) / resistance);   // TODO: GameManager's "damageFactor"'s value instead of 1
        return currentDamage;
    }

    /// <summary>
    /// Choose and play audio according to situation
    /// </summary>
    /// <param name="collision"></param>
    private void PlayAudio(Collision collision)
    {
        if (audioSource == null) return;

        audioSource.Stop();

        if (currentDamage >= maxDamage)
        {
            audioSource.clip = brokenAudioClip;
        }

        else if (collision.gameObject.CompareTag("Player"))
        {
            audioSource.clip = collidedWithCatAudioClip;
        }

        else
        {
            audioSource.clip = collidedWithObjectAudioClip;
        }

        audioSource.Play();
    }

    /// <summary>
    /// Increment score and break object if max damage
    /// has been reached
    /// </summary>
    private void ManageDamage()
    {
        if (currentDamage >= maxDamage)
        {
            if (ScoreManager) ScoreManager.IncrementScore(scorePerObject * GameManager.Instance.ScoreFactorForRupture);

            collisionPosition = transform.position;

            //Instantiate(brokenObjectPrefab, collisionPosition, Quaternion.identity);
            Instantiate(smokeVfx, collisionPosition, Quaternion.identity);
            broken = true;
            gameObject.GetComponent<MeshRenderer>().enabled = false;

            StartCoroutine(WaitForAudio());
            
        }

        //if (scoreManager) scoreManager.IncrementScore(scorePerObject);
    }

    /// <summary>
    /// Destroy object only if audio has finished playing
    /// </summary>
    /// <returns></returns>
    IEnumerator WaitForAudio()
    {      
        yield return new WaitWhile(() => audioSource.isPlaying);    
        Destroy(gameObject);
    }
}
