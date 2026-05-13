using System;
using UnityEngine;
using static UnityEngine.InputSystem.InputAction;

public class Player_OW : MonoBehaviour
{
    public Rigidbody2D RB;
    public float Speed = 5;
    public Animator animator;
    private Vector2 startPosition;
    private float delay = 0.3f;
    void Start()
    {
        animator = GetComponent<Animator>();
        startPosition = transform.position;
    }

    void Update()
    {
        //Movement Code
        Vector2 vel = Vector2.zero;
        if (Input.GetKey(KeyCode.D))
            vel.x = Speed;
        else if (Input.GetKey(KeyCode.A))
            vel.x = -Speed;
        if (Input.GetKey(KeyCode.W))
            vel.y = Speed;
        else if (Input.GetKey(KeyCode.S))
            vel.y = -Speed;
        RB.linearVelocity = vel;

        //Animation Code
        if(Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.D))
        {
            animator.SetBool("isWalking", true);
        }
        else
        {
            animator.SetBool("isWalking", false);
        }

        if (Input.GetKey(KeyCode.W))
        {
            animator.SetFloat("Y Input", vel.y = Speed);
            animator.SetFloat("X Input", 0);
            animator.SetFloat("Last Y", vel.y = Speed);
            animator.SetFloat("Last X", 0);
        }

        if (Input.GetKey(KeyCode.S))
        {
            animator.SetFloat("Y Input", vel.y = -Speed);
            animator.SetFloat("X Input", 0);
            animator.SetFloat("Last Y", vel.y = -Speed);
            animator.SetFloat("Last X", 0);
        }

        if (Input.GetKey(KeyCode.D))
        {
            animator.SetFloat("X Input", vel.y = Speed);
            animator.SetFloat("Y Input", 0);
            animator.SetFloat("Last X", vel.y = Speed);
            animator.SetFloat("Last Y", 0);
        }

        if (Input.GetKey(KeyCode.A))
        {
            animator.SetFloat("X Input", vel.y = -Speed);
            animator.SetFloat("Y Input", 0);
            animator.SetFloat("Last X", vel.y = -Speed);
            animator.SetFloat("Last Y", 0);
        }
 
    }

    //Hazard Teleport Code
    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Hazard"))
        {
            Invoke("Teleport", delay);
        }
    }
    void Teleport()
    {
        transform.position = startPosition;
    }
}
