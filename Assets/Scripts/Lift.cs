using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Lift : MonoBehaviour
{
    public float liftPlayer = 10f;
    public float maxSpeed = 3f;

    private void OnTriggerStay(Collider other)
    {
        PlayerMovement player = other.GetComponent<PlayerMovement>();

        if (player != null)
        {
            Rigidbody rigidBody = player.rigidBody;

            if (rigidBody.velocity.y < maxSpeed)
            {
                rigidBody.AddForce(Vector3.up * liftPlayer, ForceMode.Acceleration);
            }
        }
    }
}

