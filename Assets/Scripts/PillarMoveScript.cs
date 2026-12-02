using System;
using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    public float pillarSpeed = 2f;
    void Update()
    {
        transform.position += Vector3.left * (pillarSpeed * Time.deltaTime);
    }
    
    
    
}
