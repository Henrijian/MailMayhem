using UnityEngine;

public class CarDamage : MonoBehaviour
{
    public int damageAmount = 75;
    public float knockbackForce = 8f;

    private void OnCollisionEnter(Collision collision)
    {
        CharacterStats playerStats = collision.collider.GetComponent<CharacterStats>();

        if (playerStats != null)
        {
            playerStats.TakeDamage(damageAmount);
            Debug.Log("Player hit by car! Took " + damageAmount + " damage.");

            PlayerKnockback knockback = collision.collider.GetComponent<PlayerKnockback>();
            if (knockback != null)
            {
                Vector3 direction = collision.collider.transform.position - transform.position;
                direction.y = 0;
                knockback.ApplyKnockback(direction, knockbackForce);
            }
        }
    }
}