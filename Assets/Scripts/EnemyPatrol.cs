using UnityEngine;

public class EnemyPatrol : MonoBehaviour
{
    public float Speed = 2;
    public float Distance = 3;

    private Vector3 startPosition;
    private int direction = 1;

    void Start()
    {
        startPosition = transform.position;
    }

    void Update()
    {
        transform.position += Vector3.right
                              * direction * Speed * Time.deltaTime;

        if (transform.position.x >= startPosition.x + Distance)
        {
            direction = -1;
        }

        if (transform.position.x <= startPosition.x)
        {
            direction = 1;
        }
    }
}