using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpikyFish : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        Respawn respawn = other.GetComponentInParent<Respawn>();

        if (respawn != null)
        {
            respawn.RespawnPlayer();
        }
    }
}
