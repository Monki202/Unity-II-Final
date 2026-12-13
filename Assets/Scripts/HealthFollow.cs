
using UnityEngine;

public class HealthFollow : MonoBehaviour
{
    public GameObject enemy;
    public Transform player;

    private Vector3 offset;

    void Start()
    {
        // gets the parent enemy if one isn't assigned
        if (enemy == null && transform.parent != null)
        {
            enemy = transform.parent.gameObject;
        }

        // gets the player camera if one isn't assigned
        if (player == null && Camera.main != null)
        {
            player = Camera.main.transform;
        }

        // saves the position of the health bar
        if (enemy != null)
        {
            offset = transform.position -
                enemy.transform.position;
        }
    }

    void LateUpdate()
    {
        // removes the health bar if the enemy is gone
        if (enemy == null)
        {
            Destroy(gameObject);
            return;
        }

        // keeps the health bar above the enemy
        transform.position =
            enemy.transform.position + offset;

        // makes the health bar face the player camera
        if (player != null)
        {
            transform.rotation = player.rotation;
        }
    }
}
