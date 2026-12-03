using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Trigger that becomes the player's respawn point when touched.
/// Only one checkpoint is active at a time; the active one is tinted.
/// </summary>
[RequireComponent(typeof(Collider2D))]
public class Checkpoint : MonoBehaviour
{
    [Tooltip("Optional exact respawn position. Defaults to this object's position.")]
    public Transform spawnPoint;

    [Header("Visuals (optional)")]
    public SpriteRenderer flagRenderer;
    public Color inactiveColor = new Color(0.5f, 0.5f, 0.5f, 1f);
    public Color activeColor = Color.white;

    public UnityEvent onActivated;

    static Checkpoint active;

    void Start() => SetVisual(false);

    void OnDestroy()
    {
        if (active == this) active = null;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (active == this) return;

        PlayerRespawn player = other.GetComponentInParent<PlayerRespawn>();
        if (player == null || player.IsDead) return;

        playerMovement movement = player.GetComponent<playerMovement>();
        Vector2 point = spawnPoint != null ? spawnPoint.position : transform.position;
        player.SetCheckpoint(point, movement != null ? movement.GravityDirection : 1f);

        if (active != null) active.SetVisual(false);
        active = this;
        SetVisual(true);
        onActivated.Invoke();
    }

    void SetVisual(bool isActive)
    {
        if (flagRenderer != null)
            flagRenderer.color = isActive ? activeColor : inactiveColor;
    }
}
