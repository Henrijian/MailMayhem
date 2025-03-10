using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class CharacterAnimator : MonoBehaviour
{

    public Animator animator;
    public AudioClip deathClip;

    NavMeshAgent navmeshAgent;
    CharacterCombat combat;

    protected virtual void Start()
    {
        navmeshAgent = GetComponent<NavMeshAgent>();
        combat = GetComponent<CharacterCombat>();
        combat.OnAttack += OnAttack;
        combat.OnBattle += OnBattle;
        combat.OnNormal += OnNormal;
        combat.OnDeath += OnDeath;
    }

    protected virtual void Update()
    {
        animator.SetFloat("Speed Percent", navmeshAgent.velocity.magnitude / navmeshAgent.speed, .1f, Time.deltaTime);
    }

    protected virtual void OnAttack()
    {
        animator.SetBool("Attack", true);
        animator.SetBool("inBattle", false);
    }

    protected virtual void OnBattle()
    {
        animator.SetBool("inBattle", true);
    }

    protected virtual void OnNormal()
    {
        animator.SetBool("Attack", false);
        animator.SetBool("inBattle", false);
    }

    protected virtual void OnDeath()
    {
        AudioSource audioSource = animator.gameObject.AddComponent<AudioSource>();
        audioSource.PlayOneShot(deathClip);

        animator.SetBool("isDead", true);
    }
}
