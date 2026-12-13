
using UnityEngine;

public class EnemyAttack : MonoBehaviour
{
    public Transform attackTransform;
    public float attackRadius;
    public float attackDamage = 10.0f;

    public void Attack()
    {
        // checks if the enemy is still alive
        EnemyHealth health =
            GetComponentInParent<EnemyHealth>();

        if (!isActiveAndEnabled ||
            (health != null && health.IsDead))
        {
            return;
        }

        if (attackTransform == null)
            return;

        // checks if the player is within attack range
        Collider[] attackHits = Physics.OverlapSphere(
            attackTransform.position, attackRadius);

        foreach (var attackHit in attackHits)
        {
            if (attackHit.gameObject.CompareTag("Player"))
            {
                PlayerHealth player =
                    attackHit.GetComponent<PlayerHealth>();

                if (player != null)
                {
                    player.TakeDamage(attackDamage);
                }
            }
        }
    }

    private void OnDrawGizmos()
    {
        // shows the enemy's attack range
        if (attackTransform != null)
        {
            Gizmos.color = Color.green;

            Gizmos.DrawWireSphere(
                attackTransform.position, attackRadius);
        }
    }
}
