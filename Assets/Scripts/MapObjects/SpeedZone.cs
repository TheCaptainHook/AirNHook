using Mirror;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpeedZone : MonoBehaviour
{
    [field:SerializeField] private float pushForce = 20f;

    private readonly HashSet<Rigidbody2D> _pushed = new();

    private void FixedUpdate()
    {
        _pushed.Clear();
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (other.isTrigger) return;

        var rb = other.attachedRigidbody;
        if (rb == null || !_pushed.Add(rb)) return;
        if (rb.bodyType != RigidbodyType2D.Dynamic) return;

        if (!rb.TryGetComponent(out NetworkRigidbodyUnreliable2D netRb) || !netRb.authority) return;

        rb.AddForce(transform.right * pushForce);
    }
}
