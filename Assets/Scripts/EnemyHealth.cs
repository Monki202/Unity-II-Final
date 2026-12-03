
using UnityEngine;
using UnityEngine.UI;

public class EnemyHealth : MonoBehaviour
{
    public Image healthBar;
    public GameObject healthBarObj;
    public float enemyHealth = 100f;
    public float currentHealth;

    void Start()
    {
        currentHealth = enemyHealth;
    }

    public void TakeDamage(float damage)
    {
        if (currentHealth <= 0)
            return;

        currentHealth -= damage;

        if (healthBar != null)
        {
            healthBar.fillAmount =
                currentHealth / enemyHealth;
        }

        if (currentHealth <= 0)
        {
            Dead();
        }
    }

    void Dead()
    {
        if (healthBarObj != null)
        {
            Destroy(healthBarObj);
        }

        Destroy(gameObject);
    }
}
