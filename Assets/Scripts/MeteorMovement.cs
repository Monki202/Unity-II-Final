
using UnityEngine;

public class MeteorMovement : MonoBehaviour
{
    // references for the timer and meteor destination
    public LevelTimer levelTimer;
    public Transform impactPoint;

    // settings for the meteor rotation
    public bool rotateMeteor = true;
    public Vector3 rotationSpeed = new Vector3(5f, 10f, 5f);

    private Vector3 startingPosition;

    private void Start()
    {
        // saves the meteor's original position
        startingPosition = transform.position;
    }

    private void Update()
    {
        if (levelTimer == null || impactPoint == null)
            return;

        // moves the meteor based on the timer's progress
        transform.position = Vector3.Lerp(
            startingPosition,
            impactPoint.position,
            levelTimer.Progress
        );

        // slowly rotates the meteor as it moves
        if (rotateMeteor)
        {
            transform.Rotate(rotationSpeed * Time.deltaTime);
        }
    }
}
