using UnityEngine;

public class MoveWall : MonoBehaviour
{
    public float moveSpeed = 2f;
    public float waitTime = 0.5f;

    private Vector3 startPos;
    private Vector3 targetPos;
    private bool movingToTarget = true;
    private float waitTimer;

    void Start()
    {
        startPos = transform.position;

        Transform moveTo = transform.Find("MoveTo");

        if (moveTo == null)
        {
            enabled = false;
            return;
        }

        targetPos = moveTo.position;
    }

    void Update()
    {
        Vector3 destination = movingToTarget ? targetPos : startPos;

        // Move toward the destination
        transform.position = Vector3.MoveTowards(
            transform.position,
            destination,
            moveSpeed * Time.deltaTime
        );

        // Check if we've arrived
        if (Vector3.Distance(transform.position, destination) < 0.01f)
        {
            waitTimer += Time.deltaTime;

            if (waitTimer >= waitTime)
            {
                movingToTarget = !movingToTarget;
                waitTimer = 0f;
            }
        }
    }
}
