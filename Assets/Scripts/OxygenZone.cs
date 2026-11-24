using UnityEngine;

// The area where the oxygen tank is broken (the end of level 2). Put this on an object with a trigger
// collider: while the player is inside, their oxygen drains. Outside it nothing happens.
[RequireComponent(typeof(Collider))]
public class OxygenZone : MonoBehaviour
{
    public string enterMessage = "Your oxygen tank is leaking! Find the air bubbles!";

    // when the component is first added, make the collider a trigger so the player can swim through it
    void Reset()
    {
        GetComponent<Collider>().isTrigger = true;
    }

    void OnTriggerEnter(Collider other)
    {
        OxygenSystem oxygen = OxygenSystem.FromCollider(other);
        if (oxygen != null) oxygen.EnterZone(this);
    }

    void OnTriggerExit(Collider other)
    {
        OxygenSystem oxygen = other.GetComponentInParent<OxygenSystem>();
        if (oxygen != null) oxygen.ExitZone(this);
    }

    // shows the zone in the scene view so it is easy to place and size
    void OnDrawGizmos()
    {
        BoxCollider box = GetComponent<BoxCollider>();
        if (box == null) return;

        Gizmos.matrix = transform.localToWorldMatrix;
        Gizmos.color = new Color(1f, 0.25f, 0.25f, 0.9f);
        Gizmos.DrawWireCube(box.center, box.size);
        Gizmos.color = new Color(1f, 0.25f, 0.25f, 0.08f);
        Gizmos.DrawCube(box.center, box.size);
    }
}
