using UnityEngine;

public class CatClickGameOver : MonoBehaviour
{
    public GameOverManager gameOverManager; 

    void OnMouseDown()
    {
        Debug.Log("Cat clicked!");
        if (gameOverManager != null)
        {
            gameOverManager.Trigger("You clicked the cat!");
        }
    }
}
