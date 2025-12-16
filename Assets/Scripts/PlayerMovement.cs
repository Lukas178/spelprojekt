using System;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    private Rigidbody2D rb; //Deklarerar en Rigidbody-variabel
    private SpriteRenderer sprite; //Deklarerar en Rigidbody-variabel
    private Animator anim; //Deklarerar en Animator-variabel
    [SerializeField] private float speed = 5f; //Deklarerar en float som ska styra spelarens hastighet
                                               // SerializeField gör att variabeln går att ändra från editorn
    [SerializeField] private float jumpHeight = 10f; //Deklarerar en float som ska styra spelarens hastighet

    [SerializeField] private AudioSource jumpSound; //Deklarerar en AudioSource-variabel som ska spela upp ett hopp-ljud
    private float horizontalInput; //En variabel som lagrar åt vilket håll användaren trycker (-1 är vänster, 1 är höger)


    enum MovementState { idle, running, jumping, falling, doubleJumping } //Skapar en enum som heter MovementState med fyra olika states
    MovementState state = MovementState.idle;

    Boolean IsGrounded()
    {
        //Kollar om spelaren nuddar marken genom att skicka ut en liten "ray" nedåt från spelarens position
        return Physics2D.BoxCast(sprite.bounds.center, sprite.bounds.size, 0f, Vector2.down, 0.1f, LayerMask.GetMask("Ground"));
    }


    void Start()
    {
        rb = GetComponent<Rigidbody2D>(); //Hämtar Rigidbody-komponenten på spelobjektet och lagrar i rb
        sprite = GetComponent<SpriteRenderer>(); //Hämtar Sprite-komponenten på spelobjektet och lagrar i sprite
        anim = GetComponent<Animator>(); //Hämtar Animator-komponenten på spelobjektet och lagrar i anim
    }
    void Update()
    {
        horizontalInput = Input.GetAxis("Horizontal"); //Lyssnar efter om användaren trycker till höger eller till vänster och sparar i horizontalInput
        rb.linearVelocity = new Vector2(horizontalInput * speed, rb.linearVelocity.y); //Sätter en hastighet på rigidbodyn på spelaren

        state = MovementState.idle; //Sätter default state till idle
        //Om användaren rör sig till vänster - Vänd spelarens sprite och spela "springanimationen"
        if (rb.linearVelocity.x < 0)
        {
            sprite.flipX = true;
            state = MovementState.running;
        }
        if (rb.linearVelocity.x > 0)
        {
            sprite.flipX = false;
            state = MovementState.running;
        }

        //Om användaren trycker space - Hoppa
        if (Input.GetKeyDown(KeyCode.Space) && IsGrounded())
        {
            //jumpSound.Play();
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpHeight);
        }


        anim.SetInteger("state", (int)state); //Sätter parameter "state" i animatorn till värdet av variabeln state

    }
}