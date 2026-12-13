
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.AI;
using System.Collections;

public class EnemyHealth : MonoBehaviour
{
    public Image healthBar;
    public GameObject healthBarObj;
    public float enemyHealth = 100f;
    public float currentHealth;

    // settings for the death animation
    [Header("Death Animation")]
    public Animator animator;
    public string deathAnimationState = "Death";
    public float deathAnimationDuration = 2f;

    public bool IsDead { get; private set; }

    void Start()
    {
        // sets the enemy to full health
        currentHealth = enemyHealth;

        // gets the animator if one isn't assigned
        if (animator == null)
        {
            animator = GetComponentInChildren<Animator>();
        }

        UpdateHealthBar();
    }

    public void TakeDamage(float damage)
    {
        // prevents the enemy from taking damage after death
        if (IsDead)
            return;

        // subtracts health from the enemy
        currentHealth = Mathf.Clamp(
            currentHealth - damage, 0f, enemyHealth);

        UpdateHealthBar();

        // checks if the enemy has died
        if (currentHealth <= 0)
        {
            Dead();
        }
    }

    void UpdateHealthBar()
    {
        // updates the health bar
        if (healthBar != null)
        {
            healthBar.fillAmount = enemyHealth > 0f
                ? currentHealth / enemyHealth
                : 0f;
        }
    }

    void Dead()
    {
        // prevents the death function from running twice
        if (IsDead)
            return;

        IsDead = true;

        // removes the health bar
        if (healthBarObj != null)
        {
            Destroy(healthBarObj);
        }

        // stops the enemy from patrolling
        foreach (PatrolEnemy patrol in
            GetComponentsInChildren<PatrolEnemy>())
        {
            patrol.enabled = false;

            if (patrol.meshSurface != null)
            {
                patrol.meshSurface.enabled = true;
            }
        }

        // stops the enemy from attacking
        foreach (EnemyAttack attack in
            GetComponentsInChildren<EnemyAttack>())
        {
            attack.enabled = false;
        }

        // stops the enemy from moving
        NavMeshAgent agent = GetComponent<NavMeshAgent>();

        if (agent != null)
        {
            agent.enabled = false;
        }

        // stops the enemy's particle effects
        foreach (ParticleSystem particles in
            GetComponentsInChildren<ParticleSystem>())
        {
            particles.Stop();
        }

        // stops the enemy's sounds
        foreach (AudioSource audio in
            GetComponentsInChildren<AudioSource>())
        {
            audio.Stop();
        }

        StartCoroutine(DeathSequence());
    }

    IEnumerator DeathSequence()
    {
        // plays the death animation if one exists
        if (animator != null &&
            animator.runtimeAnimatorController != null &&
            animator.HasState(0,
                Animator.StringToHash(deathAnimationState)))
        {
            // stops the other animation layers
            for (int i = 1; i < animator.layerCount; i++)
            {
                animator.SetLayerWeight(i, 0f);
            }

            animator.Play(deathAnimationState, 0, 0f);

            yield return null;

            // waits for the death animation to finish
            while (animator != null &&
                animator.isActiveAndEnabled &&
                animator.GetCurrentAnimatorStateInfo(0)
                    .IsName(deathAnimationState) &&
                animator.GetCurrentAnimatorStateInfo(0)
                    .normalizedTime < 1f)
            {
                yield return null;
            }
        }
        else
        {
            // waits before removing the placeholder enemy
            yield return new WaitForSeconds(
                deathAnimationDuration);
        }

        // removes the enemy
        Destroy(gameObject);
    }
}
