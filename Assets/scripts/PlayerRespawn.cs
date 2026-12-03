using System.Collections;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Handles death and respawning at the last checkpoint.
/// Remembers the gravity direction at the checkpoint, so it also works in gravity-flip levels.
/// </summary>
[RequireComponent(typeof(playerMovement))]
public class PlayerRespawn : MonoBehaviour
{
    [Tooltip("Seconds between dying and reappearing at the checkpoint.")]
    public float respawnDelay = 0.5f;

    [Tooltip("Hook up a death sound, particles, screen shake...")]
    public UnityEvent onDeath;
    public UnityEvent onRespawn;

    public bool IsDead { get; private set; }

    playerMovement movement;
    Rigidbody2D rb;
    Renderer[] renderers;

    Vector2 respawnPoint;
    float respawnGravity = 1f;

    void Awake()
    {
        movement = GetComponent<playerMovement>();
        rb = GetComponent<Rigidbody2D>();
        renderers = GetComponentsInChildren<Renderer>();
    }

    void Start()
    {
        // Until a checkpoint is touched, respawn where the level started.
        respawnPoint = transform.position;
        respawnGravity = movement.GravityDirection;
    }

    public void SetCheckpoint(Vector2 point, float gravityDirection)
    {
        respawnPoint = point;
        respawnGravity = gravityDirection;
    }

    public void Die()
    {
        if (IsDead) return;
        StartCoroutine(DieRoutine());
    }

    IEnumerator DieRoutine()
    {
        IsDead = true;
        SaveSystem.RegisterDeath();

        movement.SetInputEnabled(false);
        rb.linearVelocity = Vector2.zero;
        rb.simulated = false;
        SetVisible(false);
        onDeath.Invoke();

        yield return new WaitForSeconds(respawnDelay);

        // Gravity first: flipping can nudge the transform, the teleport then sets the final position.
        movement.SetGravityDirection(respawnGravity);
        movement.Teleport(respawnPoint);
        rb.simulated = true;
        SetVisible(true);
        movement.SetInputEnabled(true);

        IsDead = false;
        onRespawn.Invoke();
    }

    void SetVisible(bool visible)
    {
        foreach (Renderer r in renderers) r.enabled = visible;
    }
}
