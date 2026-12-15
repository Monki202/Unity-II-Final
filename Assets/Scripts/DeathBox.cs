
using UnityEngine;
using UnityEngine.SceneManagement;

public class DeathBox : MonoBehaviour
{
    // where the player will be teleported to
    public Transform respawnPoint;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // reloads the scene if no respawn point is assigned
            if (respawnPoint == null)
            {
                SceneManager.LoadScene(
                    SceneManager.GetActiveScene().name);
                return;
            }

            CharacterController controller =
                other.GetComponent<CharacterController>();

            FPMovement movement =
                other.GetComponent<FPMovement>();

            // temporarily disables the character controller
            if (controller != null)
                controller.enabled = false;

            // teleports the player back to the start of the room
            other.transform.position = respawnPoint.position;

            // resets the player's falling velocity
            if (movement != null)
                movement.ResetVerticalVelocity();

            // enables the character controller again
            if (controller != null)
                controller.enabled = true;
        }
    }
}
