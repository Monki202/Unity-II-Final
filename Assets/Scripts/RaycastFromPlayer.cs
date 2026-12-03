
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using TMPro;

public class RaycastFromPlayer : MonoBehaviour
{
    // settings for picking up objects
    public float raycastDistance = 5f;
    public Transform pickupDestination;

    private PickupObj heldObj;

    // references for the pickup UI
    public GameObject messageBox;
    public Image pickupHandOpen;
    public Image interactHandOpen;
    public Image pickupHandClosed;
    public TMP_Text pickupPrompt;
    public TMP_Text buttonPrompt;

    // audio references
    public AudioClip wrongBuzzer;
    public AudioClip rightBuzzer;

    public FPMovement playerController;

    void Start()
    {
        // gets the player movement script
        playerController = GetComponentInParent<FPMovement>();

        if (interactHandOpen != null)
            interactHandOpen.enabled = false;

        if (buttonPrompt != null)
            buttonPrompt.text = "";

        UpdatePrompt("", false, false);
    }

    void Update()
    {
        // prevents interaction when movement is disabled
        if (playerController != null &&
            !playerController.enabled)
        {
            UpdatePrompt("", false, false);
            return;
        }

        if (Keyboard.current == null)
            return;

        // allows the player to drop the box they're holding
        if (heldObj != null)
        {
            UpdatePrompt("Press F to Drop", false, true);

            if (Keyboard.current.fKey.wasPressedThisFrame)
            {
                heldObj.Drop();
                heldObj = null;
            }

            return;
        }

        UpdatePrompt("", false, false);

        // checks what the player is looking at
        RaycastHit hit;

        if (Physics.Raycast(
            transform.position,
            transform.forward,
            out hit,
            raycastDistance,
            ~0,
            QueryTriggerInteraction.Ignore))
        {
            PickupObj box =
                hit.collider.GetComponentInParent<PickupObj>();

            // checks if the object can be picked up
            if (box != null && !box.IsHeld)
            {
                UpdatePrompt("Press F to Pick Up", true, false);

                if (Keyboard.current.fKey.wasPressedThisFrame &&
                    pickupDestination != null)
                {
                    // assigns the pickup position to the box
                    box.destinationObj = pickupDestination;

                    box.Pickup();
                    heldObj = box;
                }
            }
        }

        // shows the interaction raycast for testing
        Debug.DrawRay(
            transform.position,
            transform.forward * raycastDistance,
            Color.green);
    }

    // updates the pickup text and hand icons
    void UpdatePrompt(string prompt, bool open, bool closed)
    {
        if (pickupPrompt != null)
            pickupPrompt.text = prompt;

        if (pickupHandOpen != null)
            pickupHandOpen.enabled = open;

        if (pickupHandClosed != null)
            pickupHandClosed.enabled = closed;
    }
}
