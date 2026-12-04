using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManagerScript : MonoBehaviour
{
    [SerializeField] private GameObject gameOverUI;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
     void Start()
    {
        gameOverUI.SetActive(false);
    }
     
     public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    
}
