using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TestBouncer : MonoBehaviour
{
    [SerializeField] private float f = 10;

    private void OnCollisionEnter(Collision other) {
        if (other.gameObject.CompareTag("Player")) {
            other.rigidbody.AddForce(0, f, 0, ForceMode.Impulse);
        }
    }
}
