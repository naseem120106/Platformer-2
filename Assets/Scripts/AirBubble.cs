using UnityEngine;

// A floating air bubble. Swim into it to get oxygen back. It pops, then respawns after a while so the
// player can never get permanently stuck without air. Put it on an object with a trigger collider.
[RequireComponent(typeof(Collider))]
public class AirBubble : MonoBehaviour
{
    public float oxygenAmount = 30f;       // about 8 seconds of air
    public float respawnSeconds = 20f;
    public float bobHeight = 0.25f;        // gentle up and down movement so bubbles are easy to spot
    public float bobSpeed = 1.5f;

    private Collider trigger;
    private Renderer[] renderers;
    private Vector3 startPosition;
    private float respawnTimer;
    private bool available = true;

    public bool IsAvailable => available;

    void Reset()
    {
        GetComponent<Collider>().isTrigger = true;
    }

    void Awake()
    {
        trigger = GetComponent<Collider>();
        renderers = GetComponentsInChildren<Renderer>();
        startPosition = transform.position;
    }

    void Update()
    {
        if (available)
        {
            transform.position = startPosition + Vector3.up * (Mathf.Sin(Time.time * bobSpeed) * bobHeight);
            return;
        }

        respawnTimer -= Time.deltaTime;
        if (respawnTimer <= 0f) SetAvailable(true);
    }

    void OnTriggerEnter(Collider other)
    {
        if (!available) return;

        OxygenSystem oxygen = OxygenSystem.FromCollider(other);
        // don't waste the bubble if the tank is already full
        if (oxygen == null || oxygen.IsFull) return;

        oxygen.AddOxygen(oxygenAmount);
        respawnTimer = respawnSeconds;
        SetAvailable(false);
    }

    // we hide the bubble instead of switching the object off, so this script keeps running to bring it back
    private void SetAvailable(bool value)
    {
        available = value;
        trigger.enabled = value;
        foreach (Renderer part in renderers) part.enabled = value;
    }
}
