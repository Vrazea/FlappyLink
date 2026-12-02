using System;
using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    public float pillarMoveSpeed = 10f;
    private Rigidbody2D rb;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
         rb.linearVelocity = Vector3.left * (pillarMoveSpeed * Time.deltaTime);
    }
    
    
    
}
