using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class PlayerAnimator : CharacterAnimator 
{
    // Tracks the forward direction from the last frame.
    private Vector3 lastForward;

    void Awake() 
    {
        EquipmentManager.instance.onEquipmentChanged += OnEquipmentChanged;
    }

    protected override void Start() 
    {
        base.Start();
        // Initialize the last forward direction.
        lastForward = transform.forward;
    }
    
    void Update() 
    {
        UpdateTurnAnimation();
    }
    
    /// <summary>
    /// Calculates the character's turn based on the change in forward direction
    /// and updates the "Turn" parameter in the animator.
    /// </summary>
    private void UpdateTurnAnimation() 
    {
        // Calculate the signed angle between last frame's forward and current forward.
        float turnAngle = Vector3.SignedAngle(lastForward, transform.forward, Vector3.up);
        
        // Optionally, smooth the turning value for a more gradual blend.
        float currentTurn = animator.GetFloat("Turn");
        float smoothedTurn = Mathf.Lerp(currentTurn, turnAngle, Time.deltaTime * 5f);
        animator.SetFloat("Turn", smoothedTurn);
        
        // Update lastForward for the next frame.
        lastForward = transform.forward;
    }

    protected override void OnAttack() 
    {
        // Attack animation logic.
        base.OnAttack();
    }

    void OnEquipmentChanged(Equipment newItem, Equipment oldItem) 
    {
        if (oldItem != null) 
        {
            if (oldItem.equipSlot == EquipmentSlot.Weapon) 
            {
                // Handle unequipping old weapon.
            }
            if (oldItem.equipSlot == EquipmentSlot.Shield) 
            {
                // Handle unequipping old shield.
            }
        }

        if (newItem != null) 
        {
            if (newItem.equipSlot == EquipmentSlot.Weapon) 
            {
                // Set new animation from new weapon.
            }
            if (newItem.equipSlot == EquipmentSlot.Shield) 
            {
                // Set new animation from new shield.
            }
        }
    }
}