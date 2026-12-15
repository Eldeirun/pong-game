using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;

public class BallScript : MonoBehaviour
{
    public Rigidbody2D rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public float ballSpeed = 5.0f;
    public float ballAngleDegree;
    public float ballAngleRadians;
    public Vector2 movement;
    void Start()
    {
        rb =  GetComponent<Rigidbody2D>();
        ballAngleDegree = UnityEngine.Random.Range(0.0f, 359.99f);
        ballAngleRadians = ballAngleDegree * math.PI / 180.0f;
    }

    // Update is called once per frame
    void Update()
    {
        ballAngleRadians = ballAngleDegree * math.PI / 180.0f;
        movement = ballSpeed * (Vector2.up * math.sin(ballAngleRadians) + Vector2.right * math.cos(ballAngleRadians));
        rb.linearVelocity = movement;
    
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag.Equals("Paddle"))
        {
            ballAngleDegree = 180.0f - ballAngleDegree ;
            ballAngleRadians = ballAngleDegree * math.PI / 180.0f;
        }
        else if (collision.gameObject.tag.Equals("Wall"))
        {
            ballAngleDegree = -ballAngleDegree;
            ballAngleRadians = ballAngleDegree * math.PI / 180.0f;
        }
    }
    
}
