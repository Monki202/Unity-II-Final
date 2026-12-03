
using UnityEngine;
using System.Collections.Generic;

public class TriggerPlate : MonoBehaviour
{
    // determines what color box activates this plate
    public PickupObj.BoxColor requiredColor;

    // references for the plate animation and sound
    public Animator animator;
    public AudioClip click;

    private AudioSource audioSource;

    // keeps track of whether the plate is activated
    public bool buttonPressed = false;

    private HashSet<Collider> boxesOnPlate =
        new HashSet<Collider>();

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    private void OnTriggerStay(Collider other)
    {
        // checks if the object on the plate is a box
        PickupObj box =
            other.GetComponentInParent<PickupObj>();

        if (box == null || box.IsHeld)
            return;

        // checks if the box is the correct color
        if (box.boxColor == requiredColor)
        {
            boxesOnPlate.Add(other);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        // removes the box when it leaves the plate
        boxesOnPlate.Remove(other);
    }

    void Update()
    {
        // removes boxes that were picked up or destroyed
        boxesOnPlate.RemoveWhere(col =>
            col == null ||
            !col.enabled ||
            !col.gameObject.activeInHierarchy ||
            col.GetComponentInParent<PickupObj>() == null ||
            col.GetComponentInParent<PickupObj>().IsHeld);

        // checks if a correct box is still on the plate
        bool pressed = boxesOnPlate.Count > 0;

        if (pressed != buttonPressed)
        {
            buttonPressed = pressed;

            // plays the sound when the plate is pressed
            if (buttonPressed &&
                audioSource != null && click != null)
            {
                audioSource.PlayOneShot(click);
            }

            // moves the plate up or down
            if (animator != null)
            {
                animator.SetFloat(
                    "UpDown",
                    buttonPressed ? -1f : 2f);
            }
        }
    }
}
