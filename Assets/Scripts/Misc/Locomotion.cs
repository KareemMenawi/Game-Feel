using UnityEngine;

public class Locomotion : MonoBehaviour
{
    [SerializeField] private float moveSpeed;
    private float moveX;
    private Rigidbody2D _rigidbody2D;
    private bool _canMove = true;
    private Knockback _knockBack;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        _rigidbody2D = GetComponent<Rigidbody2D>();
        _knockBack = GetComponent<Knockback>();
    }
    private void OnEnable()
    {
        _knockBack.OnKnockbackStart += DisableMove;
        _knockBack.OnKnockbackStop += CanMove;
    }
    private void OnDisable()
    {
        _knockBack.OnKnockbackStart -= DisableMove;
        _knockBack.OnKnockbackStop -= CanMove;
    }
    private void FixedUpdate()
    {
        Move();
    }
    private void Move()
    {
        if (!_canMove) 
            return; 

        _rigidbody2D.linearVelocity = new Vector2(moveX * moveSpeed, _rigidbody2D.linearVelocityY);
    }
    public void SetCurrentDirection(float currentDirection)
    {
        moveX = currentDirection;
    }

    private void CanMove()
    {
        _canMove = true;
    }
    private void DisableMove()
    {
        _canMove = false;
    }
}
