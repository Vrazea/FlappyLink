using System;
using Unity.VisualScripting;
using UnityEngine;

public class FlyingScript : MonoBehaviour
{
    
    [SerializeField] float Speed = 2f;

    private Rigidbody2D rb;
    private bool isJumppressed = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        gameOverUI.SetActive(false);
        Time.timeScale = 1.0f;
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
    [SerializeField] private GameObject gameOverUI;
    private void OnCollisionEnter2D(Collision2D other)
    {
        EndGame();
    }
    public void EndGame()
    {
        gameOverUI.SetActive(true);
        Time.timeScale = 0.0f;
    }
}
