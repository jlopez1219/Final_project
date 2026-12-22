using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    public Rigidbody2D RB;
    public float Speed = 1.5f;
    public float Distance = 3;

    private Vector2 startPosition;
    private Vector2 targetPosition;

    void Start()
    {
        startPosition = RB.position;
        targetPosition = startPosition + Vector2.up * Distance;
    }

    void FixedUpdate()
    {
        RB.MovePosition(Vector2.MoveTowards(
            RB.position,
            targetPosition,
            Speed * Time.fixedDeltaTime));

        if (Vector2.Distance(RB.position, targetPosition) < 0.05f)
        {
            if (targetPosition == startPosition)
            {
                targetPosition = startPosition + Vector2.up * Distance;
            }
            else
            {
                targetPosition = startPosition;
            }
        }
    }
}