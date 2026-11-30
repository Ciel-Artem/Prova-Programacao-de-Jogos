using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShoot : MonoBehaviour
{
    [SerializeField] private GameObject _bulletPrefab;
    [SerializeField] private float _bulletSpeed = 10f;
    [SerializeField] private float _spawnOffset = 0.5f;
    [SerializeField] private float _spawnHeight = 0f;     // raise if your pivot is at the feet
    [SerializeField] private float _attackDuration = 0.3f; // match your shoot animation length

    private Animator anim;
    private PlayerControl player;

    void Start()
    {
        anim = GetComponent<Animator>();
        player = GetComponent<PlayerControl>();
    }

    private void OnAttack(InputValue inputValue)
    {
        if (inputValue.isPressed)
        {
            FireBullet();
        }
    }

    private void FireBullet()
    {
        Vector2 direction = player.FacingDirection.normalized;

        if (direction == Vector2.zero)
            direction = Vector2.down;

        player.FreezeForAttack(_attackDuration);
        anim.SetTrigger("Shoot");

        Vector3 spawnPosition = transform.position
            + new Vector3(0f, _spawnHeight, 0f)
            + (Vector3)(direction * _spawnOffset);

        GameObject bullet = Instantiate(_bulletPrefab, spawnPosition, Quaternion.identity);

        Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();
        rb.linearVelocity = direction * _bulletSpeed;
    }
}