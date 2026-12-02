using System;
using UnityEngine;
using Object = UnityEngine.Object;

public class PillarSpawnScript : MonoBehaviour
{

    public GameObject spawnPillars;
    
    private void SpawnPillar()
    {
        GameObject newPillar = Instantiate(spawnPillars, transform.position, Quaternion.identity);
       
        
        
    }

    
    [SerializeField] float spawnCooldown = 2f; 
    private float passedTime;

    void Update()
    {
        passedTime = passedTime + Time.deltaTime;

        if (passedTime >= spawnCooldown)
        {
            SpawnPillar();
            passedTime = 0;
            Debug.Log("Spawning Pillar");
        }
        
    }
    
}
