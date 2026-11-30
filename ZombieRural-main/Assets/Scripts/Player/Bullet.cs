using UnityEngine;

public class Bullet : MonoBehaviour
{
    public EnemyHealth enemyHealth;

    private void Start()
    {
        enemyHealth = FindFirstObjectByType<EnemyHealth>();
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        Destroy(gameObject);
        
        if(collision.gameObject.tag == "Enemy")
        {
            enemyHealth.TakeDamage(1);
        }
    }
}
