using Unity.VisualScripting;
using UnityEngine;
using TMPro;

public class ScoreScript : MonoBehaviour
{
    
    void Start()
    {
        _scoreText = GetComponent<TextMeshProUGUI>();
    }

    private int scoreGain = 1;
    private float score;
    private TextMeshProUGUI _scoreText;
    private ScoreScript scoreDisplay = GameObject.FindAnyObjectByType<ScoreScript>();
    void OnTriggerEnter (Collider coll)
    {
        if (coll.CompareTag ("Player"))
        { 
            score += scoreGain;
            scoreDisplay = "Score :" + score;
        }
    }
    
}
