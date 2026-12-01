using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SlipperyPlatform : MonoBehaviour
{

    public float slipperyAcceleration = 3f;
    public float slipperyDeceleration = 1f;

    private float originalAcceleration;
    private float originalDeceleration;

    private void OnCollisionEnter(Collision collision)
    {
        PlayerMovement player = collision.gameObject.GetComponent<PlayerMovement>();

        if (player != null)
        {
            originalAcceleration = player.acceleration;
            originalDeceleration = player.deceleration;

            player.deceleration = slipperyDeceleration;
            player.acceleration = slipperyAcceleration;
        }
    }

    private void OnCollisionExit(Collision collision)
    {
        PlayerMovement player = collision.gameObject.GetComponent<PlayerMovement>();

        if (player != null)
        {
            player.deceleration = originalDeceleration;
            player.acceleration = originalAcceleration;
        }
    }

}
