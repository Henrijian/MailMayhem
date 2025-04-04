using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Player : MonoBehaviour {

    #region Singleton
    public static Player instance;
    void Awake() {
        instance = this;
    }
    #endregion

    public CharacterCombat playerCombatManager;
    public PlayerStats playerStats;

    // References to movement and input components
    public PlayerMotor playerMotor;
    public PlayerController playerController;

    // Flag to prevent repeated death handling
    private bool isDead = false;

    void Start() {
        // Set the minimap target on start.
        GameObject.Find("MinimapCamera").GetComponent<Minimap>().player = transform;

        // Subscribe to events for player stats.
        playerStats.OnHealthReachedZero += Die;
        playerStats.OnHungerReachedZero += Die;
        playerStats.OnThirstyhReachedZero += Die;
    }

    void Die() {
        if (isDead) return;
        isDead = true;

        // Trigger death routines.
        playerCombatManager.Death();

        // Enable death UI.
        GameObject.Find("GameManager").GetComponent<RespawnManager>().DeathUI.SetActive(true);
        
        // Disable the battle health slider.
        if (GetComponent<CharacterCombat>().healthSlider)
        {
            GetComponent<CharacterCombat>().healthSlider.gameObject.SetActive(false);
        }

        // Disable movement and input components to prevent further movement.
        if (playerMotor != null) {
            playerMotor.enabled = false;
        }
        if (playerController != null) {
            playerController.enabled = false;
        }
        
        // Stop the NavMeshAgent to ensure the player no longer moves.
        UnityEngine.AI.NavMeshAgent navAgent = GetComponent<UnityEngine.AI.NavMeshAgent>();
        if (navAgent != null) {
            navAgent.speed = 0f;         // Set movement speed to zero.
            navAgent.isStopped = true;     // Stop the agent immediately.
            navAgent.ResetPath();          // Clear any existing path.
        }
    }
}