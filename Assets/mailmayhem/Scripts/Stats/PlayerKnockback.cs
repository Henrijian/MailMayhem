using UnityEngine;

public class PlayerKnockback : MonoBehaviour
{
    public CharacterController controller;

    // Knockback settings
    public float knockbackDuration = 0.3f;
    public float knockbackForce = 8f;
    // Optionally, remove vertical force by zeroing out the y component.
    public bool onlyHorizontal = true;

    // Curve for smoothing knockback force deceleration.
    public AnimationCurve knockbackCurve = AnimationCurve.EaseInOut(0, 1, 0.3f, 0);

    // Gravity settings
    public float gravity = -9.81f;

    // Internal state
    private Vector3 knockbackDirection;
    private float knockbackTimer = 0f;
    private bool isKnockbackActive = false;

    // Vertical velocity is simulated independently.
    private float verticalVelocity = 0f;

    private void Awake()
    {
        if (controller == null)
            controller = GetComponent<CharacterController>();
    }

    /// <summary>
    /// Call this method to apply knockback.
    /// </summary>
    /// <param name="direction">The direction of the knockback.</param>
    /// <param name="force">A multiplier to further control force.</param>
    public void ApplyKnockback(Vector3 direction, float force)
    {
        if (isKnockbackActive)
            return;

        // If you want only horizontal knockback, zero the vertical component.
        if (onlyHorizontal)
            direction.y = 0;

        knockbackDirection = direction.normalized;
        knockbackForce = force;

        // Reset state for a new knockback event.
        knockbackTimer = 0f;
        isKnockbackActive = true;
    }

    private void Update()
    {
        // Update gravity always. If the controller is not grounded,
        // simulate gravity continuously.
        if (!controller.isGrounded)
        {
            verticalVelocity += gravity * Time.deltaTime;
        }
        else if (!isKnockbackActive)
        {
            // When on the ground and not undergoing knockback, reset vertical velocity.
            verticalVelocity = 0f;
        }

        Vector3 movement = Vector3.zero;

        // If a knockback is active, calculate its current effect.
        if (isKnockbackActive)
        {
            // Evaluate the knockback deceleration over its duration.
            float curveMultiplier = knockbackCurve.Evaluate(knockbackTimer);
            Vector3 kbVel = knockbackDirection * knockbackForce * curveMultiplier;

            movement += kbVel;
            knockbackTimer += Time.deltaTime;

            // End knockback after the duration expires.
            if (knockbackTimer >= knockbackDuration)
            {
                isKnockbackActive = false;
            }
        }

        // Always add vertical movement (gravity).
        movement.y = verticalVelocity;

        // Apply the computed movement.
        if (controller.enabled)
            controller.Move(movement * Time.deltaTime);
    }
}