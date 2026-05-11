using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public bool start;
    public InputActionReference move;
    public float speed;
    public Vector2 horizontalMovement;
    private Rigidbody2D rb;
    public bool dialogAcitve;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (start && !dialogAcitve)
        {
            horizontalMovement = move.action.ReadValue<Vector2>();
            rb = GetComponent<Rigidbody2D>();
            rb.MovePosition(rb.position + horizontalMovement * speed * Time.deltaTime);
        }
    }
}
