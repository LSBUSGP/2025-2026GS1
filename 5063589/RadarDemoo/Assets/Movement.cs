using UnityEngine;
using UnityEngine.InputSystem;

public class Movement : MonoBehaviour
{
    public Rigidbody body;
    public float speed = 5;
    private Vector3 velocity;
    InputAction moveAction;

    private void Start()
    {
        moveAction = InputSystem.actions.FindAction("Move");
        body.constraints = RigidbodyConstraints.FreezeRotation;
    }

    private void Update()
    {
        Vector2 input = moveAction.ReadValue<Vector2>();
        velocity.x = input.x * speed;
        velocity.z = input.y * speed;
    }

    private void FixedUpdate()
    {
        body.linearVelocity = velocity;
    }

}
