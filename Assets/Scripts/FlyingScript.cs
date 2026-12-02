using UnityEngine;

public class FlyingScript : MonoBehaviour
{
    
    [SerializeField] float Speed = 2f;

    private Rigidbody2D rb;
    private bool isJumppressed = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }
    
    
    
    void Update()
    {
        isJumppressed = Input.GetKey(KeyCode.Space);
    }

    void FixedUpdate()
    {
        if (isJumppressed)
        {
            rb.linearVelocity = new Vector2(0f, Speed);
        }
    }
    
    
    
    
    
    
    
    
}
