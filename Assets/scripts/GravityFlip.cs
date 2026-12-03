using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

/// <summary>
/// Level mechanic: flip gravity so the player falls "up" and walks on the ceiling.
/// Add this component to the player only in levels that use the mechanic;
/// the movement controller itself stays the same in every level.
///
/// Default keys: E / Up Arrow (keyboard), Y / Triangle (gamepad).
/// </summary>
[RequireComponent(typeof(playerMovement))]
public class GravityFlip : MonoBehaviour
{
    [Tooltip("If true, the player must be standing on something to flip (classic puzzle rule).")]
    public bool requireGrounded = true;
    [Tooltip("Minimum seconds between two flips.")]
    public float cooldown = 0.15f;

    [Tooltip("Hook up a flip sound / particles / screen effect.")]
    public UnityEvent onFlip;

    playerMovement movement;
    PlayerRespawn respawn;
    InputAction flipAction;
    float lastFlipTime = float.NegativeInfinity;

    void Awake()
    {
        movement = GetComponent<playerMovement>();
        respawn = GetComponent<PlayerRespawn>();

        flipAction = new InputAction("FlipGravity", InputActionType.Button);
        flipAction.AddBinding("<Keyboard>/e");
        flipAction.AddBinding("<Keyboard>/upArrow");
        flipAction.AddBinding("<Gamepad>/buttonNorth");
    }

    void OnEnable()
    {
        flipAction.performed += OnFlipPressed;
        flipAction.Enable();
    }

    void OnDisable()
    {
        flipAction.performed -= OnFlipPressed;
        flipAction.Disable();
    }

    void OnDestroy() => flipAction?.Dispose();

    void OnFlipPressed(InputAction.CallbackContext _) => TryFlip();

    public bool TryFlip()
    {
        if (PauseMenu.IsPaused || !movement.InputEnabled) return false;
        if (respawn != null && respawn.IsDead) return false;
        if (requireGrounded && !movement.IsGrounded) return false;
        if (Time.time - lastFlipTime < cooldown) return false;

        lastFlipTime = Time.time;
        movement.SetGravityDirection(-movement.GravityDirection);
        onFlip.Invoke();
        return true;
    }
}
