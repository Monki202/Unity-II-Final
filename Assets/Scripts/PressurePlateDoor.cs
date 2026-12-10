
using UnityEngine;

public class PressurePlateDoor : MonoBehaviour
{

    //public AudioClip doorOpenSound;
    //public AudioSource audioSource;

    // all the plates needed to open this door
    public TriggerPlate[] requiredPlates;

    // the part of the door that moves
    public Transform door;

    // settings for opening the door
    public float openHeight = 3f;
    public float doorSpeed = 3f;

    private Vector3 closedPosition;
    private Vector3 openPosition;

    void Start()
    {
        // uses this object if no door is assigned
        if (door == null)
        {
            door = transform;
        }

        // saves the closed and open positions
        closedPosition = door.localPosition;

        openPosition =
            closedPosition + Vector3.up * openHeight;
    }

    void Update()
    {
        // checks if all the required plates are pressed
        bool allPressed =
            requiredPlates != null &&
            requiredPlates.Length > 0;

        if (allPressed)
        {
            foreach (TriggerPlate plate in requiredPlates)
            {
                if (plate == null || !plate.buttonPressed)
                {
                    allPressed = false;
                    break;
                }
            }
        }

        // determines whether the door should open or close
        Vector3 targetPosition =
            allPressed ? openPosition : closedPosition;

        // moves the door to the correct position
        door.localPosition = Vector3.MoveTowards(
            door.localPosition,
            targetPosition,
            doorSpeed * Time.deltaTime);
    }
}
