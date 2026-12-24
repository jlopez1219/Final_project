using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using UnityEngine.SceneManagement;


public class SimplePlayerController : MonoBehaviour
{
    //These are the player's Variables, the raw info that defines them
    public Animator Anim;
    public SpriteRenderer SR;
    //The Rigidbody2D is a component that gives the player physics, and is what we use to move
    public Rigidbody2D RB;
    public int Score = 0;
    public int TotalYarn = 13;
    public TMP_Text ScoreText;
    //This will control how fast the player moves
    public float Speed = 5;
    //This will control the players jump
    public float JumpStrength = 10;
    //Checks if player is on ground
    public bool isGrounded = false;
    //Start automatically gets triggered once when the objects turns on/the game starts
    void Start()
    {
        UpdateScore();
    }

    public void CollectCoin()
    {
        Score++;
        UpdateScore();
    }

    public void UpdateScore()
    {
        if (ScoreText != null)
        {
            ScoreText.text = "Yarn: " + Score + " / " + TotalYarn;
        }
    }

    //Update is a lot like Start, but it automatically gets triggered once per frame
    //Most of an object's code will be called from Update--it controls things that happen in real time
    void Update()
    {
        //The code below controls the character's movement
        Vector2 vel = RB.linearVelocity;
        vel.x = 0;
        
        //Then we use if statement to figure out what that variable should look like
        
        //If I hold the right arrow key, the player should move right. . .
        if (Keyboard.current.rightArrowKey.isPressed)
        {
            vel.x = Speed;
        }
        //If I hold the left arrow, the player should move left. . .
        if (Keyboard.current.leftArrowKey.isPressed)
        {
            vel.x = -Speed;
        }

        RB.linearVelocity = vel;
        // Jump
        if (Keyboard.current.spaceKey.wasPressedThisFrame
            && isGrounded)
        {
            RB.AddForce(Vector2.up * JumpStrength,
                ForceMode2D.Impulse);

            isGrounded = false;
        }
    // Change the direction the cat faces
        if (vel.x > 0)
        {
            SR.flipX = false;
        }

        if (vel.x < 0)
        {
            SR.flipX = true;
        }
        // Control walking animation
        Anim.SetBool("isWalking", vel.x != 0 || !isGrounded);
    }
// Check if the player lands on the ground
    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
    }

// Check if the player leaves the ground
    private void OnCollisionExit2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Ground"))
        {
            isGrounded = false;
        }
    }
    // Check if the player touches a hazard
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Hazard"))
        {
            Die();
        }
    }
    // Restart the current level
    public void Die()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}