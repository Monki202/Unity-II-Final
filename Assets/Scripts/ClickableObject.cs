
using UnityEngine;

public class ClickableObject : MonoBehaviour
{
    [Header("Click Requirements")]
    [Min(1)] public int clicksToDamage = 1;
    [Min(2)] public int clicksToHeavyDamage = 2;
    [Min(3)] public int clicksToDestroy = 3;

    [Header("Object Models")]
    public GameObject intactModel;
    public GameObject damagedModel;
    public GameObject heavilyDamagedModel;

    [Header("Debug Settings")]
    public bool showDebugMessages = true;

    private int clickCount = 0;
    private bool isDestroyed = false;

    void Start()
    {
        // starts with the undamaged model
        UpdateModel();
    }

    public void RegisterClick()
    {
        // prevents damage after the object is destroyed
        if (isDestroyed)
            return;

        // adds a hit each time the mop hits the object
        clickCount++;

        // tells us how many hits the object has received
        if (showDebugMessages)
        {
            Debug.Log(gameObject.name + " received hit: "
                + clickCount + "/" + clicksToDestroy);
        }

        // destroys the object once enough hits are reached
        if (clickCount >= clicksToDestroy)
        {
            isDestroyed = true;

            if (showDebugMessages)
            {
                Debug.Log(gameObject.name + " destroyed!");
            }

            Destroy(gameObject);
            return;
        }

        UpdateModel();
    }

    void UpdateModel()
    {
        // checks what stage of damage the object is at
        bool isIntact = clickCount < clicksToDamage;

        bool isDamaged = clickCount >= clicksToDamage
            && clickCount < clicksToHeavyDamage;

        bool isHeavilyDamaged =
            clickCount >= clicksToHeavyDamage;

        // changes the model based on the damage stage
        if (intactModel != null)
            intactModel.SetActive(isIntact);

        if (damagedModel != null)
            damagedModel.SetActive(isDamaged);

        if (heavilyDamagedModel != null)
            heavilyDamagedModel.SetActive(isHeavilyDamaged);

        // tells us what damage stage the object is at
        if (showDebugMessages)
        {
            if (isIntact)
                Debug.Log(gameObject.name + " is intact");

            else if (isDamaged)
                Debug.Log(gameObject.name + " is damaged");

            else if (isHeavilyDamaged)
                Debug.Log(gameObject.name + " is heavily damaged");
        }
    }

    void OnValidate()
    {
        // makes sure the click requirements are in order
        clicksToDamage = Mathf.Max(1, clicksToDamage);

        clicksToHeavyDamage = Mathf.Max(
            clicksToDamage + 1, clicksToHeavyDamage);

        clicksToDestroy = Mathf.Max(
            clicksToHeavyDamage + 1, clicksToDestroy);
    }
}
