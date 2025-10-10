using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem; // ADD THIS LINE
using TMPro;
using UnityEditor.Build.Content;

public class PlayerMovement : MonoBehaviour
{
    private SpriteRenderer marioSprite;
    private Transform spriteTransform;
    private bool faceRightState = true;
    public float speed = 20;
    private Rigidbody2D marioBody;
    public GameManager gameManager;
    public Transform playerSpawnPoint;
    private Vector3 initialPosition;
    public Animator marioAnimator;
    public AudioSource marioAudio;
    public AudioSource deathAudioSource;  // NEW: For death sound
    public AudioClip marioDeath;
    public float deathImpulse = 15;
    public Transform gameCamera;

    // state
    [System.NonSerialized]
    public bool alive = true;

    // Movement variables
    public float maxSpeed = 20;
    public float upSpeed = 10;
    private bool onGroundState = true;
    private float currentMoveInput = 0f; // Store move input from Input System
    private bool moving = false; // Track if Mario is currently moving
    private bool jumpedState = false; // Track if Mario just jumped

    int collisionLayerMask = (1 << 3) | (1 << 6) | (1 << 7);

    public void PlayDeathImpulse()
    {
        marioBody.AddForce(Vector2.up * deathImpulse, ForceMode2D.Impulse);
    }

    public void GameOverScene()
    {
        // stop time
        Time.timeScale = 0.0f;
        // set gameover scene
        gameManager.GameOver();
    }

    public void RestartButtonCallback(int input)
    {
        Debug.Log("Restart!");
        // Call GameManager to handle restart
        gameManager.RestartGame();
    }

    // Called by GameManager's gameRestart event
    public void GameRestart()
    {
        // reset position
        if (playerSpawnPoint != null)
        {
            marioBody.transform.position = playerSpawnPoint.position;
        }
        else
        {
            marioBody.transform.position = new Vector3(-5.33f, -4.69f, 0.0f);
        }

        marioBody.linearVelocity = Vector2.zero;

        // reset sprite direction
        faceRightState = true;
        marioSprite.flipX = false;

        // reset animator
        marioAnimator.SetBool("onGround", true);
        marioAnimator.SetFloat("xSpeed", 0f);
        marioAnimator.SetTrigger("gameRestart");

        // reset state
        alive = true;
        moving = false;
        jumpedState = false;

        // reset camera position
        if (gameCamera != null)
            gameCamera.position = new Vector3(0, 0, -10);
    }

    // Start is called before the first frame update
    void Start()
    {
        spriteTransform = transform.Find("Sprite");
        marioSprite = spriteTransform.GetComponent<SpriteRenderer>();
        if (marioAnimator == null)
        {
            marioAnimator = spriteTransform.GetComponent<Animator>();
        }
        // Set to be 30 FPS
        Application.targetFrameRate = 30;
        marioBody = GetComponent<Rigidbody2D>();

        // update animator state
        marioAnimator.SetBool("onGround", onGroundState);
    }

    // Update is called once per frame
    void Update()
    {
        // Update animation based on current speed
        marioAnimator.SetFloat("xSpeed", Mathf.Abs(marioBody.linearVelocity.x));
    }

    void OnCollisionEnter2D(Collision2D col)
    {
        if (((collisionLayerMask & (1 << col.transform.gameObject.layer)) > 0) & !onGroundState)
        {
            onGroundState = true;
            // update animator state
            marioAnimator.SetBool("onGround", onGroundState);
        }
    }

    // FixedUpdate may be called once per frame. See documentation for details.
    void FixedUpdate()
    {
        if (alive && moving)
        {
            Move(faceRightState == true ? 1 : -1);
        }
    }

    // ========== REFACTORED METHODS ==========

    // Method to flip Mario's sprite based on direction
    void FlipMarioSprite(int value)
    {
        if (value == -1 && faceRightState)
        {
            faceRightState = false;
            marioSprite.flipX = true;
            if (marioBody.linearVelocity.x > 0.05f)
                marioAnimator.SetTrigger("onSkid");
        }
        else if (value == 1 && !faceRightState)
        {
            faceRightState = true;
            marioSprite.flipX = false;
            if (marioBody.linearVelocity.x < -0.05f)
                marioAnimator.SetTrigger("onSkid");
        }
    }

    // Method to apply movement force
    void Move(int value)
    {
        Vector2 movement = new Vector2(value, 0);
        // check if it doesn't go beyond maxSpeed
        if (marioBody.linearVelocity.magnitude < maxSpeed)
            marioBody.AddForce(movement * speed);
    }

    // Public method to handle movement input (called by Input System)
    public void MoveCheck(int value)
    {
        if (value == 0)
        {
            moving = false;
            marioBody.linearVelocity = new Vector2(0, marioBody.linearVelocity.y);
        }
        else
        {
            FlipMarioSprite(value);
            moving = true;
        }
    }

    // Public method to handle jump (called by Input System)
    public void Jump()
    {
        if (alive && onGroundState)
        {
            // jump
            marioBody.AddForce(Vector2.up * upSpeed, ForceMode2D.Impulse);
            onGroundState = false;
            jumpedState = true;
            // update animator state
            marioAnimator.SetBool("onGround", onGroundState);
            PlayJumpSound();
        }
    }

    // Public method to handle jump hold (called by Input System)
    public void JumpHold()
    {
        if (alive && jumpedState)
        {
            // jump higher
            marioBody.AddForce(Vector2.up * upSpeed * 30, ForceMode2D.Force);
            jumpedState = false;
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Enemy") && alive)
        {
            // Check if Mario is above the enemy (stomping)
            // If Mario's bottom is above enemy's center, it's a stomp
            bool isStomping = transform.position.y > other.transform.position.y + 0.3f;

            if (!isStomping)
            {
                // Side collision - Mario dies
                Debug.Log("Collided with goomba from the side!");
                marioAnimator.Play("sprite_ded");
                deathAudioSource.PlayOneShot(marioDeath);
                alive = false;
            }
            // If stomping, GoombaStomper script will handle it
        }
    }

    public void PlayJumpSound()
    {
        // play jump sound
        marioAudio.PlayOneShot(marioAudio.clip);
    }

    // ========== INPUT SYSTEM CALLBACKS ==========

    // Called when Jump action is triggered (spacebar or W key)
    public void OnJump()
    {
        Jump(); // Call the refactored method
    }

    // Called when Move action changes (A/D or Arrow keys)
    public void OnMove(InputValue input)
    {
        if (!alive) return;

        float moveValue = input.Get<float>(); // Returns -1, 0, or 1

        if (moveValue != 0)
        {
            int direction = moveValue > 0 ? 1 : -1;
            MoveCheck(direction); // Call the refactored method
        }
        else
        {
            MoveCheck(0); // Stop moving
        }
    }

    // Optional: Called when Jump is held down (if you added a jumphold action)
    public void OnJumphold(InputValue value)
    {
        JumpHold(); // Call the refactored method
    }
}