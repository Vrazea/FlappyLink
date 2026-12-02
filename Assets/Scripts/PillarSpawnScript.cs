using System;
using UnityEngine;
using Object = UnityEngine.Object;
using Random = UnityEngine.Random;

public class PillarSpawnScript : MonoBehaviour
{

    public GameObject spawnPillars;
    
    private void SpawnPillar()
    {
        var position = new Vector3(transform.position.x,Random.Range(0,5.0f),0);
        GameObject newPillar = Instantiate(spawnPillars, position, Quaternion.identity);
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
