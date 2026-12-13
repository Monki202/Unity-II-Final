
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PickupObj : MonoBehaviour
{
    // determines what color box this is
    public enum BoxColor
    {
        Red,
        Blue,
        Green
    }

    public BoxColor boxColor;

    // name shown when holding the object
    public string itemDisplayName;

    // references for picking up the box
    public Transform destinationObj;

    private Rigidbody rb;
    private Collider[] boxColliders;

    public bool IsHeld { get; private set; }

    // gets the name of the object being held
    public string GetDisplayName()
    {
        if (!string.IsNullOrWhiteSpace(itemDisplayName))
        {
            return itemDisplayName;
        }

        return boxColor.ToString() + " Box";
    }

    void Awake()
    {
        // gets the rigidbody and colliders on the box
        rb = GetComponent<Rigidbody>();
        boxColliders = GetComponentsInChildren<Collider>();
    }

    public void Pickup()
    {
        // drops the box if we're already holding it
        if (IsHeld)
        {
            Drop();
            return;
        }

        if (destinationObj == null)
            return;

        IsHeld = true;

        // disables physics while holding the box
        rb.useGravity = false;
        rb.isKinematic = true;

        foreach (Collider col in boxColliders)
        {
            col.enabled = false;
        }

        // moves the box to the pickup position
        transform.SetParent(destinationObj);
        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.identity;
    }

    public void Drop()
    {
        // removes the box from the player
        transform.SetParent(null);

        IsHeld = false;

        // enables physics so the box falls again
        foreach (Collider col in boxColliders)
        {
            col.enabled = true;
        }

        rb.isKinematic = false;
        rb.useGravity = true;
    }
}
