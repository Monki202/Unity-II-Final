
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

    // references for the pickup ui
    public GameObject messageBox;
    public Image pickupHandOpen;
    public Image interactHandOpen;
    public Image pickupHandClosed;
    public TMP_Text pickupPrompt;
    public TMP_Text buttonPrompt;

    // references for the held item indicator
    [Header("Held Item Indicator")]
    public GameObject heldItemPanel;
    public TMP_Text heldItemText;

    // audio references
    public AudioClip wrongBuzzer;
    public AudioClip rightBuzzer;

    public FPMovement playerController;

    void Start()
    {
        // gets the player movement script
        if (playerController == null)
        {
            playerController =
                GetComponentInParent<FPMovement>();
        }

        UpdatePrompt("", false, false);
        UpdateHeldItemUI();
    }

    void Update()
    {
        // updates the item currently being held
        UpdateHeldItemUI();

        // prevents interaction when the player is using a keypad
        if (playerController == null ||
            !playerController.enabled)
        {
            UpdatePrompt("", false, false);
            return;
        }

        if (Keyboard.current == null)
            return;

        // checks if the player pressed e
        bool interactPressed =
            Keyboard.current.eKey.wasPressedThisFrame;

        // checks if there is a keypad nearby
        KeypadDoor nearbyKeypad =
            KeypadDoor.GetNearestKeypad(
                playerController.gameObject);

        // gives the keypad priority over picking up boxes
        if (nearbyKeypad != null)
        {
            UpdatePrompt("", false, false);

            if (interactPressed)
            {
                nearbyKeypad.Interact();
            }

            return;
        }

        // allows the player to drop the box they're holding
        if (heldObj != null)
        {
            UpdatePrompt("Press E to Drop", false, true);

            if (interactPressed)
            {
                heldObj.Drop();
                heldObj = null;

                UpdateHeldItemUI();
                UpdatePrompt("", false, false);
            }

            return;
        }

        UpdatePrompt("", false, false);

        RaycastHit hit;

        // checks what the player is looking at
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
                UpdatePrompt(
                    "Press E to Pick Up", true, false);

                if (interactPressed &&
                    pickupDestination != null)
                {
                    // assigns the pickup position to the box
                    box.destinationObj = pickupDestination;

                    box.Pickup();
                    heldObj = box;

                    UpdateHeldItemUI();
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

    // shows what object the player is currently holding
    void UpdateHeldItemUI()
    {
        if (heldObj != null && !heldObj.IsHeld)
        {
            heldObj = null;
        }

        bool isHolding = heldObj != null;

        // shows or hides the indicator
        if (heldItemPanel != null)
        {
            heldItemPanel.SetActive(isHolding);
        }

        // updates the name of the held object
        if (heldItemText != null)
        {
            heldItemText.text = isHolding
                ? "Holding: " + heldObj.GetDisplayName()
                : "";
        }
    }
}
