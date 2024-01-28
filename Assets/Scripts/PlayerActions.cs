using System;
using System.Collections;
using UnityEngine;

public class PlayerActions : MonoBehaviour
{
    [SerializeField]
    private float clawRange = 1f;
    [SerializeField]
    private float clawStrength = 2f;
    [SerializeField]
    private float clawCooldown = 2f;
    [SerializeField]
    private float clawDamage = 2f;
    [SerializeField]
    private Vector3 clawOffset = new(0f, 0.3f, 0f);
    [SerializeField]
    private float clawAreaAngle = 22.5f;

    private float timeToNextClawHit;

    void Update()
    {
        if (Input.GetButtonDown("Fire1") && timeToNextClawHit > clawCooldown)
        {
            StartCoroutine(ClawHit());
        }
        
        if (Input.GetButtonDown("Cancel"))
        {
            Application.Quit();
        }

        timeToNextClawHit += Time.deltaTime;

        // Debug
        for (int i = -1; i <= 1; i++)
        {
            Vector3 origin = transform.position + clawOffset;
            Vector3 direction = transform.TransformDirection(Quaternion.AngleAxis(i * clawAreaAngle, Vector3.up) * Vector3.forward);

            Debug.DrawRay(origin, direction * clawRange, Color.blue);
        }
    }

    private IEnumerator ClawHit()
    {
        yield return new WaitForFixedUpdate();

        timeToNextClawHit = 0f;

        for (int i = -1; i <= 1; i++)
        {
            Vector3 origin = transform.position + clawOffset;
            Vector3 direction = transform.TransformDirection(Quaternion.AngleAxis(i * clawAreaAngle, Vector3.up) * Vector3.forward);

            if (Physics.Raycast(origin, direction, out RaycastHit hit, clawRange))
            {
                //Debug.Log("Hit " + hit.rigidbody.gameObject.name + timeToNextClawHit);
                if (hit.rigidbody) hit.rigidbody.AddForce(transform.TransformDirection(Vector3.forward) * clawStrength, ForceMode.Impulse);

                if (hit.collider)
                {
                    BreakableObject bo = hit.collider.gameObject.GetComponent<BreakableObject>();
                    if (bo) bo.GetDamage(clawDamage);
                }
                yield break;
            }
        }

        yield break;
    }
}
