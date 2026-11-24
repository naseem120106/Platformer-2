using System.Collections.Generic;
using UnityEngine;

// Lives on the player (it adds itself the first time the player touches a zone or bubble).
// Oxygen only drains while the player is inside an OxygenZone, which is the area at the end of level 2
// where the tank breaks. Air bubbles and bubble streams give oxygen back. At zero the player "dies"
// and respawns at the last checkpoint with a full tank.
public class OxygenSystem : MonoBehaviour
{
    // tuning values, all editable in the inspector while playing
    public float maxOxygen = 100f;
    public float drainPerSecond = 4f;            // about 25 seconds of air from full
    public float sprintDrainMultiplier = 1.5f;   // sprinting makes you breathe harder
    public float safeRefillPerSecond = 25f;      // refill speed once back in normal water
    [Range(0f, 1f)] public float lowOxygenFraction = 0.25f;

    private float oxygen;
    private int deaths;

    // the zones/streams the player is currently inside (a set, so a zone can't be counted twice)
    private readonly HashSet<OxygenZone> zones = new HashSet<OxygenZone>();
    private readonly HashSet<BubbleStream> streams = new HashSet<BubbleStream>();

    private PlayerMovement movement;
    private Respawn respawn;
    private GUIStyle hudStyle;

    public float Oxygen => oxygen;
    public float Fraction => oxygen / maxOxygen;
    public bool IsFull => oxygen >= maxOxygen - 0.01f;
    public bool IsLow => Fraction <= lowOxygenFraction;
    public bool IsInZone => zones.Count > 0;
    public bool IsInStream => streams.Count > 0;
    public int Deaths => deaths;

    // finds the OxygenSystem for whatever collider touched us, and adds one if the player doesn't have it yet
    public static OxygenSystem FromCollider(Collider other)
    {
        OxygenSystem system = other.GetComponentInParent<OxygenSystem>();
        if (system == null)
        {
            PlayerMovement player = other.GetComponentInParent<PlayerMovement>();
            if (player != null) system = player.gameObject.AddComponent<OxygenSystem>();
        }
        return system;
    }

    void Awake()
    {
        oxygen = maxOxygen;
        movement = GetComponent<PlayerMovement>();
        respawn = GetComponent<Respawn>();
    }

    public void EnterZone(OxygenZone zone)
    {
        // only warn when we come in from outside, not when moving between overlapping zones
        if (zones.Count == 0) GameManager.Instance?.ShowMessage(zone.enterMessage, 3f);
        zones.Add(zone);
    }

    public void ExitZone(OxygenZone zone)
    {
        zones.Remove(zone);
    }

    public void EnterStream(BubbleStream stream)
    {
        streams.Add(stream);
    }

    public void ExitStream(BubbleStream stream)
    {
        streams.Remove(stream);
    }

    public void AddOxygen(float amount)
    {
        oxygen = Mathf.Clamp(oxygen + amount, 0f, maxOxygen);
    }

    void Update()
    {
        // zones/streams that got switched off while we were inside never send an exit, so tidy up here
        zones.RemoveWhere(zone => zone == null || !zone.isActiveAndEnabled);
        streams.RemoveWhere(stream => stream == null || !stream.isActiveAndEnabled);

        float streamRate = 0f;
        foreach (BubbleStream stream in streams)
        {
            streamRate = Mathf.Max(streamRate, stream.refillPerSecond);
        }

        if (streamRate > 0f)
        {
            // breathing from a bubble stream: no drain, and it refills
            AddOxygen(streamRate * Time.deltaTime);
        }
        else if (zones.Count > 0)
        {
            float drain = drainPerSecond;
            if (movement != null && movement.IsSprinting) drain *= sprintDrainMultiplier;
            AddOxygen(-drain * Time.deltaTime);
        }
        else
        {
            AddOxygen(safeRefillPerSecond * Time.deltaTime);
        }

        if (oxygen <= 0f) Die();
    }

    // out of air: back to the last checkpoint with a full tank
    private void Die()
    {
        deaths++;
        GameManager.Instance?.ShowMessage("You ran out of oxygen!", 3f);
        if (respawn != null) respawn.RespawnPlayer();
        oxygen = maxOxygen;
    }

    // oxygen bar, low oxygen warning and a red tint, drawn like the stamina bar
    private void OnGUI()
    {
        // zone only mechanic: the bar is hidden when we're outside and the tank is full
        if (!IsInZone && !IsInStream && IsFull) return;

        if (hudStyle == null)
        {
            hudStyle = new GUIStyle(GUI.skin.label) { fontSize = 26, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
        }

        Color previous = GUI.color;
        bool danger = IsLow && !IsInStream;
        float flash = danger ? Mathf.PingPong(Time.time * 4f, 1f) : 0f;

        if (danger)
        {
            // the lower the tank, the stronger the red tint (up to 25%)
            GUI.color = new Color(1f, 0.1f, 0.1f, 0.25f * (1f - Fraction / lowOxygenFraction));
            GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
        }

        float barWidth = 240f;
        float barHeight = 18f;
        Rect bar = new Rect(Screen.width / 2f - barWidth / 2f, Screen.height - 80f, barWidth, barHeight);
        GUI.color = new Color(0f, 0f, 0f, 0.5f);
        GUI.DrawTexture(bar, Texture2D.whiteTexture);

        Color fill = new Color(0.4f, 0.85f, 1f);                       // normal: light blue
        if (IsInStream) fill = new Color(0.5f, 1f, 0.8f);              // breathing bubble air: green-blue
        if (danger) fill = Color.Lerp(new Color(0.9f, 0.2f, 0.2f), Color.white, flash);
        GUI.color = fill;
        GUI.DrawTexture(new Rect(bar.x + 2f, bar.y + 2f, (barWidth - 4f) * Fraction, barHeight - 4f), Texture2D.whiteTexture);

        GUI.color = Color.white;
        GUI.Label(new Rect(bar.x, bar.y - 22f, barWidth, 20f), "Oxygen " + Mathf.CeilToInt(oxygen) + " / " + Mathf.CeilToInt(maxOxygen));
        if (danger)
        {
            GUI.color = Color.Lerp(Color.white, new Color(1f, 0.3f, 0.3f), flash);
            GUI.Label(new Rect(0, 100, Screen.width, 40), "LOW OXYGEN", hudStyle);
        }

        GUI.color = previous;
    }
}
