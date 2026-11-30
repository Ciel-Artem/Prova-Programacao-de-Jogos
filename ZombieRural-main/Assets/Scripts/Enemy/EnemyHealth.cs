using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    
    Animator anim;

    public int MaxHealth = 2;
    public int Health;

    private bool isDead;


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

            FindFirstObjectByType<Score>().AddKill();

            anim.SetTrigger("Morte");

            Destroy(gameObject, 0.8f);
        }
    }


}