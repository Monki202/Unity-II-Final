
using UnityEngine;
using System.Collections.Generic;

public class KeypadDoor : MonoBehaviour
{
    [Header("Keypad Settings")]
    public string password = "1234";
    public Animator doorAnimator;
    public Keypad keypadUI;

    [Header("Interaction Settings")]
    public GameObject interactionPrompt;

    private bool keypadActive = false;
    private bool completed = false;

    private GameObject player;

    // keeps track of the nearby keypads
    private static List<KeypadDoor> nearbyKeypads =
        new List<KeypadDoor>();

    void Start()
    {
        if (interactionPrompt != null)
            interactionPrompt.SetActive(false);
    }

    // gets the closest available keypad
    public static KeypadDoor GetNearestKeypad(GameObject player)
    {
        KeypadDoor nearest = null;
        float closestDistance = float.MaxValue;

        foreach (KeypadDoor keypad in nearbyKeypads)
        {
            if (keypad == null ||
                !keypad.isActiveAndEnabled ||
                keypad.completed ||
                keypad.keypadActive ||
                keypad.player != player ||
                keypad.keypadUI == null)
                continue;

            float distance = Vector3.Distance(
                player.transform.position,
                keypad.transform.position);

            if (distance < closestDistance)
            {
                closestDistance = distance;
                nearest = keypad;
            }
        }

        return nearest;
    }

    private void OnTriggerEnter(Collider other)
    {
        // checks if the player entered the keypad trigger
        FPMovement movement =
            other.GetComponentInParent<FPMovement>();

        if (movement == null || completed)
            return;

        player = movement.gameObject;

        // adds this keypad to the nearby keypads
        if (!nearbyKeypads.Contains(this))
            nearbyKeypads.Add(this);

        if (interactionPrompt != null && !keypadActive)
            interactionPrompt.SetActive(true);
    }

    private void OnTriggerExit(Collider other)
    {
        // checks if the player left the keypad trigger
        FPMovement movement =
            other.GetComponentInParent<FPMovement>();

        if (movement == null || movement.gameObject != player)
            return;

        nearbyKeypads.Remove(this);

        if (interactionPrompt != null)
            interactionPrompt.SetActive(false);
    }

    public void Interact()
    {
        // makes sure the keypad can be interacted with
        if (!nearbyKeypads.Contains(this) ||
            keypadActive || completed)
            return;

        if (keypadUI == null || player == null)
            return;

        keypadActive = true;

        if (interactionPrompt != null)
            interactionPrompt.SetActive(false);

        // opens the keypad ui
        keypadUI.Open(player, password, doorAnimator, this);
    }

    public void InteractionFinished(bool success)
    {
        keypadActive = false;

        // prevents the keypad from being used again
        // after the correct password is entered
        if (success)
        {
            completed = true;
            nearbyKeypads.Remove(this);

            if (interactionPrompt != null)
                interactionPrompt.SetActive(false);

            enabled = false;
            return;
        }

        // shows the prompt again if the player is nearby
        if (nearbyKeypads.Contains(this) &&
            interactionPrompt != null)
        {
            interactionPrompt.SetActive(true);
        }
    }

    private void OnDisable()
    {
        nearbyKeypads.Remove(this);

        if (interactionPrompt != null)
            interactionPrompt.SetActive(false);
    }
}
