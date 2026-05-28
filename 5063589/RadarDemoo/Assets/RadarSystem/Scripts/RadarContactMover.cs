using UnityEngine;

// <summary for the brief>//
/// Demo script — makes a RadarContact wander around so you can see it
/// moving on the radar.
/// </summary>
[RequireComponent(typeof(RadarContact))]
public class RadarContactMover : MonoBehaviour
{
    [Tooltip("How fast this object wanders.")]
    public float speed = 3f;

    [Tooltip("How often (seconds) it picks a new direction.")]
    public float changeInterval = 2f;

    private Vector3 direction;
    private float timer;

    private void Start()
    {
        PickNewDirection();
    }

    private void Update()
    {
        timer -= Time.deltaTime;
        if (timer <= 0f) PickNewDirection();

        Vector3 move = direction * speed * Time.deltaTime;
        move.y = 0f;
        transform.position += move;
    }

    private void PickNewDirection()
    {
        direction = new Vector3(
            Random.Range(-1f, 1f), 0f, Random.Range(-1f, 1f)).normalized;
        timer = changeInterval;
    }
}
