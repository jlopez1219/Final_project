using UnityEngine;

public class EnemyPatrol : MonoBehaviour
{
    public float Speed = 2;
    public float PatrolDistance = 3;
    public SpriteRenderer SR;

    private float StartX;
    private bool MovingRight = true;

    void Start()
    {
        StartX = transform.position.x;
    }

    void Update()
    {
        if (MovingRight)
        {
            transform.Translate(Vector3.right * Speed * Time.deltaTime);

            if (transform.position.x >= StartX + PatrolDistance)
            {
                MovingRight = false;
            }
        }
        else
        {
            transform.Translate(Vector3.left * Speed * Time.deltaTime);

            if (transform.position.x <= StartX - PatrolDistance)
            {
                MovingRight = true;
            }
        }

        // Flip the dog when it changes direction
        SR.flipX = !MovingRight;
    }
}