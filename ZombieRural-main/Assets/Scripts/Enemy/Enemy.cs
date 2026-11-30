using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float moveSpeed = 2f;

    // NEW: attack settings
    public float attackRange = 1f;      // distance at which the enemy starts attacking
    public float attackCooldown = 1.5f; // time between attacks
    public float attackDuration = 0.6f; // how long the enemy stands still (match your attack animation)

    // NEW: prefab spawned when the enemy attacks
    public GameObject attackPrefab;
    public float prefabSpawnOffset = 0.5f; // distance in front of the enemy, toward the player

    Rigidbody2D rb;
    Transform target;
    Vector2 moveDirection;

    Animator anim;
    private Vector2 lastMoveDirection;

    private bool canMove = true; // NEW
    private float nextAttackTime = 0f; // NEW

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
    }

    void Start()
    {
        target = GameObject.Find("Player").transform;
    }

    void Update()
    {
        // CHANGED: only chase while not attacking
        if (target && canMove)
        {
            Vector2 direction = (target.position - transform.position).normalized;
            moveDirection = direction;

            // NEW: start an attack when close enough and off cooldown
            float distance = Vector2.Distance(target.position, transform.position);
            if (distance <= attackRange && Time.time >= nextAttackTime)
            {
                StartCoroutine(Attack(direction));
            }
        }

        Animate();
    }

    void FixedUpdate()
    {
        rb.linearVelocity = moveDirection * moveSpeed;
    }

    void Animate()
    {
        if (rb.linearVelocity.magnitude > 0)
        {
            lastMoveDirection = rb.linearVelocity.normalized;
        }

        anim.SetFloat("MoveX", rb.linearVelocity.x);
        anim.SetFloat("MoveY", rb.linearVelocity.y);
        anim.SetFloat("MoveMagnitude", rb.linearVelocity.magnitude);
        anim.SetFloat("LastMoveX", lastMoveDirection.x);
        anim.SetFloat("LastMoveY", lastMoveDirection.y);
    }

    // NEW: stand still, face the player, play the attack, then resume
    private IEnumerator Attack(Vector2 directionToPlayer)
    {
        canMove = false;
        moveDirection = Vector2.zero;
        rb.linearVelocity = Vector2.zero;

        lastMoveDirection = directionToPlayer;

        anim.SetTrigger("Bite");

        // NEW: spawn the prefab in front of the enemy, toward the player
        if (attackPrefab != null)
        {
            Vector3 spawnPos = transform.position + (Vector3)(directionToPlayer * prefabSpawnOffset);
            Instantiate(attackPrefab, spawnPos, Quaternion.identity);
        }

        yield return new WaitForSeconds(attackDuration);

        canMove = true;
        nextAttackTime = Time.time + attackCooldown;
    }
}