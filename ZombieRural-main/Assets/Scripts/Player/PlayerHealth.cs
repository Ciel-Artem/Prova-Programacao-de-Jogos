using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    
    Animator anim;

    public int MaxHealth = 3;
    public int Health;

    private bool isDead;

    public GameManagerScript gameManager;

    void Start()
    {
        Health = MaxHealth;
        anim = GetComponent<Animator>();
    }

    public void TakeDamage(int damage)
    {
        anim.SetTrigger("Dano");
        Health -= damage;
        if(Health <= 0 && !isDead)
        {

            isDead = true;

            Invoke(nameof(CallGameOver), 1.5f);
            anim.SetTrigger("Morte");
        }
    }


    void CallGameOver()
    {
        gameManager.gameOver();
        Time.timeScale = 0f;
    }


}