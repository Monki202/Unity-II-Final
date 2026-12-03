
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class WeaponScript : MonoBehaviour
{
    // basic melee weapon settings
    public float weaponDamage = 10f;
    public float weaponRange = 2f;
    public float hitRadius = 0.4f;
    public float attackCooldown = 0.6f;

    // settings for the weapon swing
    public float swingAngle = 100f;
    public float swingSpeed = 600f;
    public float returnSpeed = 400f;

    // references for the camera and attack sound
    public Camera fpCamera;
    public AudioClip attackSound;
    public LayerMask hitLayer = ~0;

    private AudioSource audioSource;
    private Quaternion originalRotation;
    private float nextAttack = 0f;
    private bool isAttacking = false;

    private void Start()
    {
        // gets the audio source attached to the weapon
        audioSource = GetComponent<AudioSource>();

        // saves the original rotation of the weapon
        originalRotation = transform.localRotation;

        // gets the main camera if one isn't assigned
        if (fpCamera == null)
        {
            fpCamera = Camera.main;
        }
    }

    public void FireShot(InputAction.CallbackContext ctx)
    {
        // checks if the player pressed the attack button
        if (!ctx.performed)
            return;

        // prevents the player from attacking too quickly
        if (Time.time < nextAttack || isAttacking)
            return;

        nextAttack = Time.time + attackCooldown;

        // starts the weapon swing
        StartCoroutine(SwingAttack());
    }

    private void Attack()
    {
        // makes sure we have a camera assigned
        if (fpCamera == null)
            return;

        RaycastHit hit;

        // checks for objects within the melee attack range
        if (Physics.SphereCast(
            fpCamera.transform.position,
            hitRadius,
            fpCamera.transform.forward,
            out hit,
            weaponRange,
            hitLayer,
            QueryTriggerInteraction.Ignore))
        {
            // tells us what the player hit
            Debug.Log("Weapon hit: " + hit.collider.name);

            // checks if the object we hit is an enemy
            EnemyHealth enemy =
                hit.collider.GetComponentInParent<EnemyHealth>();

            // if we hit an enemy, deal damage to it
            if (enemy != null)
            {
                enemy.TakeDamage(weaponDamage);

                Debug.Log("Enemy damaged: " + weaponDamage);
            }
        }
    }

    private IEnumerator SwingAttack()
    {
        // prevents another attack while swinging
        isAttacking = true;

        // determines how far the weapon swings
        Quaternion swingRotation =
            Quaternion.Euler(0f, -swingAngle, 0f)
            * originalRotation;

        // plays the attack sound if one is assigned
        if (audioSource != null && attackSound != null)
        {
            audioSource.PlayOneShot(attackSound);
        }

        bool hasHit = false;

        // swings the weapon across the screen
        while (Quaternion.Angle(
            transform.localRotation, swingRotation) > 0.1f)
        {
            transform.localRotation = Quaternion.RotateTowards(
                transform.localRotation,
                swingRotation,
                swingSpeed * Time.deltaTime);

            // checks for an enemy halfway through the swing
            if (!hasHit && Quaternion.Angle(
                originalRotation,
                transform.localRotation) >= swingAngle / 2f)
            {
                Attack();
                hasHit = true;
            }

            yield return null;
        }

        // makes sure the attack registers
        if (!hasHit)
        {
            Attack();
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
    }
}
