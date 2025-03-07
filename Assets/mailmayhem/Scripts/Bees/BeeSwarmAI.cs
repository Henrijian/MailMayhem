using UnityEngine;
using System.Collections;

public class BeeSwarmAI : MonoBehaviour
{
    public Transform player; // Player to chase
    public float speed = 8f; // Movement speed
    public int damage = 20; // Damage per second
    public float attackDuration = 30f; // Attack duration
    public float escapeDuration = 10f; // Time bees fly away before disappearing
    private bool attacking = false;
    private AudioSource audioSource;
    private Vector3 escapeDirection;

    public void Initialize(Transform targetPlayer)
    {
        player = targetPlayer;
        StartCoroutine(AttackThenEscape());
    }

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource != null)
        {
            audioSource.Play();
        }
    }

    private void Update()
    {
        // Ensure that the bee always faces the player while flying
        if (player != null && !attacking)
        {
            Vector3 targetPosition = player.position + new Vector3(0, 1.5f, 0); // Adjust height (1.5f = head level)
            transform.position = Vector3.MoveTowards(transform.position, targetPosition, speed * Time.deltaTime);

            // Make the bee face towards the player
            Vector3 direction = player.position - transform.position;
            transform.forward = direction.normalized; // Face the player
        }

        // Adjust sound volume based on distance from the player
        AdjustBeeSound();
    }

    private void AdjustBeeSound()
    {
        if (audioSource != null && player != null)
        {
            float distance = Vector3.Distance(transform.position, player.position);
            float maxDistance = 20f;
            float minVolume = 0f;
            float maxVolume = 0.5f; // Unity's AudioSource volume ranges from 0 to 1

            // Normalize the distance to a 0-1 range (1 when close, 0 when far)
            float normalizedVolume = Mathf.InverseLerp(maxDistance, 0, distance);

            Debug.Log("Distance: " + distance + " | Volume: " + normalizedVolume);

            // Apply the volume with smooth transition
            audioSource.volume = Mathf.Lerp(minVolume, maxVolume, normalizedVolume);
        }
    }

    private IEnumerator AttackThenEscape()
    {
        // Start attacking
        yield return new WaitForSeconds(attackDuration); // Wait for the attack to finish
        attacking = true;

        // After attacking, immediately start flying away
        StartCoroutine(EscapeBehavior());
    }

    private IEnumerator EscapeBehavior()
    {
        // Set an escape direction immediately after attacking
        escapeDirection = transform.position + (Random.insideUnitSphere * 1000f); // Random direction away from current position
        float elapsed = 0f;

        // Move away from the player for the escape duration
        while (elapsed < escapeDuration)
        {
            transform.position = Vector3.MoveTowards(transform.position, escapeDirection, speed * Time.deltaTime);

            // Make the bee face away from its current position (facing direction)
            Vector3 direction = escapeDirection - transform.position;
            transform.forward = direction.normalized;

            elapsed += Time.deltaTime;
            yield return null;
        }

        // Destroy the bee after the escape duration
        Destroy(gameObject);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !attacking)
        {
            attacking = true;
            StartCoroutine(AttackPlayer(other.GetComponent<CharacterStats>()));
        }
    }

    private IEnumerator AttackPlayer(CharacterStats playerStats)
    {
        if (playerStats != null)
        {
            float elapsed = 0f;
            while (elapsed < 1f)
            {
                playerStats.TakeDamage(damage);
                elapsed += 1f;
                yield return new WaitForSeconds(1f);
            }
            // Once the attack is complete, immediately start escaping
            StartCoroutine(EscapeBehavior());
        }
    }
}
