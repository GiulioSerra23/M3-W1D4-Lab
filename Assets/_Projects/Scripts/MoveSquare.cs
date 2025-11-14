

using UnityEngine;

public class MoveSquare : MonoBehaviour
{
    [SerializeField] float maxDistance = 7f;
    private Vector2 startPosition = new Vector2(-6, 0);

    private Rigidbody2D _rb;
    private float _speed = 7f;
    
    void Start()
    {       
        if (_rb == null)
        {
            _rb = GetComponent<Rigidbody2D>();
        }
    }
    
    void FixedUpdate()
    {
        Vector2 direction = new Vector2(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical"));

        float sqrlength = direction.sqrMagnitude;
        if (sqrlength > 1)
        {
            direction /= Mathf.Sqrt(sqrlength);
        }

        if (Vector2.Distance(startPosition, _rb.position) > maxDistance)
        {
            _rb.MovePosition(startPosition);
        }
        else
        {
            _rb.position += direction * (_speed * Time.deltaTime);
        }
    }
}
