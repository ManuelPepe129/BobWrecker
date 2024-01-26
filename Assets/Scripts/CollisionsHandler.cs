using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CollisionsHandler : MonoBehaviour
{
    [SerializeField] GameObject brokenObjectPrefab;

    /// <summary>
    /// When this object collides with another
    /// it is destroyed and the broken one
    /// is instantiated in its place
    /// </summary>
    /// <param name="collision"></param>
    private void OnCollisionEnter(Collision collision)
    {
        Vector3 collisionPosition = transform.position;

        Instantiate(brokenObjectPrefab, collisionPosition, Quaternion.identity);
        Destroy(gameObject);
    }
}
