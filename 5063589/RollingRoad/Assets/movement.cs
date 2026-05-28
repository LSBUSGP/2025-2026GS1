using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class movement : MonoBehaviour
{
    private Rigidbody rb;

    public float speed;
    public bool isGrounded;

    private Quaternion targetRotation;
    public float rotationSpeed = 200f; // Degrees per second
    public float jumpHeight;

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        targetRotation = transform.rotation; // Initialize to current rotation
    }

    // Update is called once per frame
    void Update()
    {
        // Check if player is grounded using raycast
        isGrounded = Physics.Raycast(transform.position, Vector3.down, 1.1f);

        // Constant forward movement
        Vector3 velocity = transform.forward * speed;
        velocity.y = rb.linearVelocity.y;
        rb.linearVelocity = velocity;

        Turn();

        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, jumpHeight, rb.linearVelocity.z);
        }
    }

    private void Turn()
    {
        if (Input.GetKeyDown(KeyCode.A))
        {
            targetRotation *= Quaternion.Euler(0, -90, 0); // Rotate left
        }
        else if (Input.GetKeyDown(KeyCode.D))
        {
            targetRotation *= Quaternion.Euler(0, 90, 0); // Rotate right
        }

        // Smoothly rotate towards the target rotation
        transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
    }
}
