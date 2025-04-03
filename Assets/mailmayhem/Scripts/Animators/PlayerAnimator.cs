using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(AnimationAndMovementController))]
[RequireComponent(typeof(CharacterCombat))]
public class PlayerAnimator : MonoBehaviour
{

    public Animator animator;
    public AudioClip deathClip;

    // Declare reference variables
    CharacterCombat characterCombat;
    AnimationAndMovementController animationAndMovementController;

    protected virtual void Start()
    {
        characterCombat = GetComponent<CharacterCombat>();
        animationAndMovementController = GetComponent<AnimationAndMovementController>();

        characterCombat.OnAttack += OnAttack;
        characterCombat.OnBattle += OnBattle;
        characterCombat.OnNormal += OnNormal;
        characterCombat.OnDeath += OnDeath;
    }

    protected virtual void OnAttack()
    {
        // do nothing
    }

    protected virtual void OnBattle()
    {
        // do nothing
    }

    protected virtual void OnNormal()
    {
        // do nothing
    }

    protected virtual void OnDeath()
    {
        Debug.Log($"On death");
        if (!animationAndMovementController.IsDead)
        {
            animationAndMovementController.IsDead = true;

            if (animator && deathClip)
            {
                AudioSource audioSource = animator.gameObject.AddComponent<AudioSource>();
                audioSource.PlayOneShot(deathClip);
            }
        }
    }
}
