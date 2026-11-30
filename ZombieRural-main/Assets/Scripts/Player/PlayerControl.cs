using System.Collections;
using System.Collections.Generic;
using UnityEngine;

    public class PlayerControl : MonoBehaviour
    {
        
        public float movSpeed;
        float speedX, speedY;
        Rigidbody2D rb;
        
        Animator anim;
        private Vector2 lastMoveDirection;

        private bool canMove = true; // NEW
        public KeyCode stopKey = KeyCode.Space; // NEW (optional manual stop key, delete if you don't want it)
        public float stopDuration = 2f; // NEW

        // NEW: other scripts (like PlayerShoot) read the facing direction from here
        public Vector2 FacingDirection => lastMoveDirection;

        void Start()
        {
            anim = GetComponent<Animator>();
            rb = GetComponent<Rigidbody2D>();
        }

        void Update()
        {
            // NEW: optional manual temporary stop
            if (Input.GetKeyDown(stopKey) && canMove)
            {
                canMove = false;
                Invoke(nameof(EnableMovement), stopDuration);
            }

            Movement();
            Animate();
        }


        public void Movement()
        {
            float moveX = Input.GetAxisRaw("Horizontal");
            float moveY = Input.GetAxisRaw("Vertical");

            // CHANGED: save facing direction whenever there is input (only while not frozen)
            if (canMove && (moveX != 0 || moveY != 0))
            {
                lastMoveDirection = new Vector2(moveX, moveY);
            }

            // NEW: ignore input while frozen
            if (!canMove)
            {
                moveX = 0;
                moveY = 0;
            }

            speedX = moveX * movSpeed;
            speedY = moveY * movSpeed;

        }

        void FixedUpdate()
        {
            rb.linearVelocity = new Vector2(speedX, speedY);

        }

        void Animate()
        {
            anim.SetFloat("MoveX", rb.linearVelocity.x);
            anim.SetFloat("MoveY", rb.linearVelocity.y);
            anim.SetFloat("MoveMagnitude", rb.linearVelocity.magnitude);
            anim.SetFloat("LastMoveX", lastMoveDirection.x);
            anim.SetFloat("LastMoveY", lastMoveDirection.y);
        }

        // NEW: called by PlayerShoot when an attack starts
        public void FreezeForAttack(float duration)
        {
            canMove = false;
            speedX = 0;
            speedY = 0;
            rb.linearVelocity = Vector2.zero;
            CancelInvoke(nameof(EnableMovement));
            Invoke(nameof(EnableMovement), duration);
        }

        // NEW
        void EnableMovement()
        {
            canMove = true;
        }
    }