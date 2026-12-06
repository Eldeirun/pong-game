using UnityEngine;
using UnityEngine.InputSystem;
public class PlayerScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    
    [SerializeField] private InputAction playerControls;
    [SerializeField] private float moveDirection; 
    
    void Start()
    {
        playerControls.Enable();
    }

    // Update is called once per frame
    void Update()
    {
        moveDirection = playerControls.ReadValue<float>();

    }

    void FixedUpdate()
    {
        transform.Translate(Vector2.up * moveDirection * Time.deltaTime);
    }
}
