using UnityEngine;
using UnityEngine.InputSystem;
public class PlayerScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    
    [SerializeField] private InputAction playerControls;
    [SerializeField] private float moveDirection; 
    [SerializeField] private float moveSpeed = 5.0f;
    private static float screenHeight = 3.7f;
    private GameObject ball;
    void Start()
    {
        playerControls.Enable();
        ball = GameObject.FindWithTag("Ball");
    }

    // Update is called once per frame
    void Update()
    {
        moveDirection = playerControls.ReadValue<float>();

    }

    void FixedUpdate()
    {
        Vector2 pos = transform.position;
        //transform.Translate(Vector2.up * moveDirection * moveSpeed * Time.deltaTime);
        //transform.position = Vector2.MoveTowards(transform.position, screenHeightVector * moveDirection, moveDirection * moveSpeed * Time.deltaTime);
        pos.y += moveDirection * moveSpeed * Time.fixedDeltaTime;
        pos.y = Mathf.Clamp(pos.y, -screenHeight, screenHeight);
        transform.position = pos;
    }

     /* void OnCollisionEnter(Collision collision)
    {
        GameObject other = collision.gameObject;
        Rigidbody2D otherrb = other.GetComponent<Rigidbody2D>(); 
    }
    */

}
