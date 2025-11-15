using UnityEngine;

public class MovingTarget : MonoBehaviour
{
    [SerializeField] private float speed = 2.0f;
    [SerializeField] private float distance = 5.0f;
    [SerializeField] private Vector3 moveDirection = Vector3.up;

    private Vector3 startPosition;
    private Vector3 endPosition;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        startPosition = transform.position;

        // Normalize the direction vector in case it wasn't a unit vector
        moveDirection.Normalize();
        endPosition = startPosition + moveDirection * distance;
    }

    // Update is called once per frame
    void Update()
    {
        // Mathf.PingPong creates a value that goes from 0 to 'length' and back to 0.
        float pingPongValue = Mathf.PingPong(Time.time * speed, distance);

        // Lerp (Linear Interpolation) smoothly moves between start and end based on the pingPongValue
        transform.position = Vector3.Lerp(startPosition, endPosition, pingPongValue / distance);
    }
}
