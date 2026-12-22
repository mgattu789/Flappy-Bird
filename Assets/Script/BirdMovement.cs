using UnityEngine;

public class BirdMovement : MonoBehaviour
{
    public float jumpForce = 5f;
    private Rigidbody2D rb;
    public bool isAlive = true;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        if ((Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0)) && isAlive)
        {
            rb.linearVelocity = Vector2.up * jumpForce;
        }
    }
}
