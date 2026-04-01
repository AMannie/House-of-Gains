using System.Collections;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed;
    public Rigidbody2D rigidBody;
    public bool isMoving;
    public Vector2 input;
    private Animator animator;

    public LayerMask solidObjectsLayer;

    [Header("Audio")]
    [SerializeField] private AudioClip footstepSound;
    [SerializeField] private float stepCooldown = 0.3f;
    private float stepTimer = 0f;

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    private void FixedUpdate()
    {

        input.x = Input.GetAxisRaw("Horizontal");
        input.y = Input.GetAxisRaw("Vertical");
        rigidBody.linearVelocity = new Vector2(input.x, input.y).normalized * moveSpeed;

        if (input.x != 0 || input.y != 0)
        {
            isMoving = true;
            animator.SetFloat("moveX", input.x);
            animator.SetFloat("moveY", input.y);

            stepTimer -= Time.deltaTime;
            if (stepTimer <= 0f)
            {
                if (footstepSound != null && HouseOfGains.Audio.AudioManager.Instance != null)
                {
                    HouseOfGains.Audio.AudioManager.Instance.PlaySFX(footstepSound);
                }
                stepTimer = stepCooldown; 
            }
           
        }
        else
        {
            isMoving = false;
            stepTimer = 0f;
        }

        animator.SetBool("isMoving", isMoving);

        Collider2D hit = Physics2D.OverlapCircle(transform.position, 0.2f, solidObjectsLayer);

    }

    public void HaltMovement()
    {
        StopAllCoroutines(); 
        isMoving = false;
        stepTimer = 0f; 

        
        if (animator != null)
        {
            animator.SetBool("isMoving", false);
        }
    }
}