using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StickyTrash : MonoBehaviour
{
    public float speedMultiplier = 0.4f;
    public float jumpMultiplier = 0.4f;

    private float originalSpeed;
    private float originalJump;

    public float duration = 5f;
    private static bool trapIsActive = false;

    private void OnTriggerEnter(Collider other)
    {
        PlayerMovement player = other.GetComponentInParent<PlayerMovement>();

        if (player != null && !trapIsActive)
        {
            trapIsActive = true; // so there isnt any stacking of trash on same trash

            originalSpeed = player.moveSpeed;
            originalJump = player.jumpForce;

            player.moveSpeed *= speedMultiplier;
            player.jumpForce *= jumpMultiplier;

            StartCoroutine(RemoveEffect(player));
        }
    }

    IEnumerator RemoveEffect(PlayerMovement player)
    {
        yield return new WaitForSeconds(duration);

        player.moveSpeed = originalSpeed;
        player.jumpForce = originalJump;

        trapIsActive = false;
    }
}
