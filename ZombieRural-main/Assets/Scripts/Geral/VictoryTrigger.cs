using UnityEngine;

public class VictoryTrigger : MonoBehaviour
{
    public GameManagerScript gameManager; 
    public float victoryDelay = 15f;

    private bool triggered;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && !triggered)
        {
        triggered = true;
        Debug.Log("Hello!");
        Invoke(nameof(CallVictory), victoryDelay);
        }
    }

    private void CallVictory()
    {
        gameManager.GameWin();
        Time.timeScale = 0f;
    }
}