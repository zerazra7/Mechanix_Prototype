using UnityEngine;

/// <summary>
/// Kills the player on contact. Use it for spikes (solid or trigger collider)
/// and for invisible "fall zones" below the level (large trigger collider).
/// </summary>
[RequireComponent(typeof(Collider2D))]
public class Hazard : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other) => TryKill(other);

    void OnCollisionEnter2D(Collision2D collision) => TryKill(collision.collider);

    static void TryKill(Collider2D other)
    {
        PlayerRespawn player = other.GetComponentInParent<PlayerRespawn>();
        if (player != null) player.Die();
    }
}
