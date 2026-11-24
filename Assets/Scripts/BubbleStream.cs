using UnityEngine;

// A column of rising bubbles. While the player stands in it they breathe from it: oxygen stops draining and
// refills. Put it on an object with a trigger collider (the prefab adds the bubble particles as a child).
[RequireComponent(typeof(Collider))]
public class BubbleStream : MonoBehaviour
{
    public float refillPerSecond = 20f;    // empty to full in about 5 seconds

    void Reset()
    {
        GetComponent<Collider>().isTrigger = true;
    }

    void OnTriggerEnter(Collider other)
    {
        OxygenSystem oxygen = OxygenSystem.FromCollider(other);
        if (oxygen != null) oxygen.EnterStream(this);
    }

    void OnTriggerExit(Collider other)
    {
        OxygenSystem oxygen = other.GetComponentInParent<OxygenSystem>();
        if (oxygen != null) oxygen.ExitStream(this);
    }

    // shows the stream in the scene view
    void OnDrawGizmos()
    {
        BoxCollider box = GetComponent<BoxCollider>();
        if (box == null) return;

        Gizmos.matrix = transform.localToWorldMatrix;
        Gizmos.color = new Color(0.3f, 0.9f, 1f, 0.9f);
        Gizmos.DrawWireCube(box.center, box.size);
    }
}
