using System;
using UnityEngine;

public class BreakableObject : MonoBehaviour
{
    [SerializeField]
    private float health = 10f;
    [SerializeField]
    private float resistance = 1f;
    [SerializeField]
    private float minImpact = 10f;

    private void OnCollisionEnter(Collision other)
    {
        float impact = other.impulse.magnitude;
        if (impact > minImpact) GetDamage(impact / resistance);
    }

    private void GetDamage(float damage)
    {
        health -= damage;

        if (health <= 0) Break();
    }

    private void Break()
    {
        Destroy(gameObject);
    }
}
