
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using System.Collections.Generic;

public class WeaponScript : MonoBehaviour
{
    // basic melee weapon settings
    public float weaponDamage = 10f;
    public float attackCooldown = 0.6f;
    public ParticleSystem muzzleFlash;

    // settings for the weapon swing
    public float swingAngle = 100f;
    public float swingSpeed = 600f;
    public float returnSpeed = 400f;

    [Header("Hit Detection")]
    public Transform mopHead;
    public float hitRadius = 0.75f;
    public LayerMask hitLayer = ~0;

    [Header("Debug Settings")]
    public bool showDebugMessages = true;

    // reference for the attack sound
    public AudioClip attackSound;

    private AudioSource audioSource;
    private Quaternion originalRotation;
    private float nextAttack = 0f;
    private bool isAttacking = false;

    public bool usable = true;

    // keeps track of what we hit during each swing
    private HashSet<EnemyHealth> enemiesHit = new();
    private HashSet<ClickableObject> objectsHit = new();
    private HashSet<Collider> detectedColliders = new();

    private void Start()
    {
        // gets the audio source attached to the weapon
        audioSource = GetComponent<AudioSource>();

        // saves the original rotation of the weapon
        originalRotation = transform.localRotation;

        if (mopHead == null)
        {
            Debug.LogWarning("MopHead has not been assigned!");
        }
    }

    public void FireShot(InputAction.CallbackContext ctx)
    {
        if(usable == true)
        {
            // checks if the player pressed the attack button
            if (!ctx.performed)
                return;

            // prevents the player from attacking too quickly
            if (Time.time < nextAttack || isAttacking)
                return;

            nextAttack = Time.time + attackCooldown;

            StartCoroutine(SwingAttack());
        }
    }

    private void Attack(Vector3 previousPosition)
    {
        // makes sure the mophead is assigned
        if (mopHead == null)
            return;

        // checks everything the mophead passes through
        Collider[] hits = Physics.OverlapCapsule(
            previousPosition,
            mopHead.position,
            hitRadius,
            hitLayer,
            QueryTriggerInteraction.Ignore);

        foreach (Collider hit in hits)
        {
            // tells us what the mophead is detecting
            if (showDebugMessages && detectedColliders.Add(hit))
            {
                Debug.Log("Mop detected: " + hit.gameObject.name);
            }

            // checks if the mophead hit an enemy
            EnemyHealth enemy =
                hit.GetComponentInParent<EnemyHealth>();

            // only damages each enemy once per swing
            if (enemy != null && enemiesHit.Add(enemy))
            {
                enemy.TakeDamage(weaponDamage);

                if (showDebugMessages)
                {
                    Debug.Log("Enemy damaged: " + weaponDamage);
                }
            }

            // checks if the mophead hit a destructible object
            ClickableObject destructible =
                hit.GetComponentInParent<ClickableObject>();

            // only damages each object once per swing
            if (destructible != null &&
                objectsHit.Add(destructible))
            {
                destructible.RegisterClick();

                if (showDebugMessages)
                {
                    Debug.Log("Destructible object damaged: "
                        + destructible.gameObject.name);
                }
            }
        }
    }

    private IEnumerator SwingAttack()
    {
        // prevents another attack while swinging
        isAttacking = true;

        // clears everything hit from the previous swing
        enemiesHit.Clear();
        objectsHit.Clear();
        detectedColliders.Clear();

        muzzleFlash?.Play();

        if (showDebugMessages)
        {
            Debug.Log("Mop swing started");
        }

        // determines how far the weapon swings
        Quaternion swingRotation =
            Quaternion.Euler(0f, -swingAngle, 0f)
            * originalRotation;

        // plays the attack sound if one is assigned
        if (audioSource != null && attackSound != null)
        {
            audioSource.PlayOneShot(attackSound);
        }

        // swings the weapon across the screen
        while (Quaternion.Angle(
            transform.localRotation, swingRotation) > 0.1f)
        {
            // saves where the mophead was before moving
            Vector3 previousPosition = mopHead != null
                ? mopHead.position
                : transform.position;

            transform.localRotation = Quaternion.RotateTowards(
                transform.localRotation,
                swingRotation,
                swingSpeed * Time.deltaTime);

            // checks for anything the mophead hits
            Attack(previousPosition);

            yield return null;
        }

        // moves the weapon back to its original rotation
        while (Quaternion.Angle(
            transform.localRotation, originalRotation) > 0.1f)
        {
            transform.localRotation = Quaternion.RotateTowards(
                transform.localRotation,
                originalRotation,
                returnSpeed * Time.deltaTime);

            yield return null;
        }

        // resets the weapon so the player can attack again
        transform.localRotation = originalRotation;
        isAttacking = false;

        if (showDebugMessages)
        {
            Debug.Log("Mop swing finished");
        }
    }

    private void OnDrawGizmosSelected()
    {
        // shows the hit detection area in the scene view
        if (mopHead != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(mopHead.position, hitRadius);
        }
    }

    public void DisableMop()
    {
        usable = false;
    }

    public void EnableMop()
    {
        usable = true;
    }
}
