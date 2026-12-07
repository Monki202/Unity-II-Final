using System.Collections;
using UnityEngine;

public class AnimationTrigger : MonoBehaviour
{

    public float triggerCooldown = 1f;
    private bool isOnCooldown = false;
    public Animator animator;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && isOnCooldown == false)
        {
            if (animator != null)
            {
                animator.SetTrigger("PlayAnimation");
            }
            isOnCooldown = true;
            StartCoroutine(Cooldown());
        }
    }

    IEnumerator Cooldown()
    {
        yield return new WaitForSeconds(triggerCooldown);
        isOnCooldown = false;
    }
}
