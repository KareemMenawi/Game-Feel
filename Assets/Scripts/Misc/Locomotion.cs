using UnityEngine;

public class Locomotion : MonoBehaviour
{
    [SerializeField] private float moveSpeed;
    private float moveX;
    private Rigidbody2D _rigidbody2D;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _rigidbody2D = GetComponent<Rigidbody2D>();
    }
    private void FixedUpdate()
    {
        Move();
    }
    private void Move()
    {
        _rigidbody2D.linearVelocity = new Vector2(moveX * moveSpeed, _rigidbody2D.linearVelocityY);
    }
    public void SetCurrentDirection(float currentDirection)
    {
        moveX = currentDirection;
    }
}
