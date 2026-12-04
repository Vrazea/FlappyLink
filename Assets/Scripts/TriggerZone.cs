using UnityEngine;

public class TriggerZone : MonoBehaviour
{
    [SerializeField] private int pointsToAdd = 1;
    private ScoreScript scoreScript;
    private bool hasTriggered = false;
    void Start()
    {
        scoreScript = FindAnyObjectByType<ScoreScript>();
    }
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("Something entered the zone: " + other.gameObject.name + " with tag: " + other.tag);

        if (!hasTriggered && other.CompareTag("Player"))
        {
            hasTriggered = true;
            scoreScript.AddPoints(pointsToAdd);
        }
    }
}
