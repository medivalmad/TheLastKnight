
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public float walkSpeed = 5f;
    public float runSpeed = 8f;
    public float jumpForce = 12f;
    public float climbSpeed = 4f;

    public AudioClip jumpSound;

    private Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer spriteRenderer;

    private float horizontal;
    private float vertical;
    private float originalGravity;

    private bool running;
    private bool jumpRequested;
    private bool nearLadder;
    private bool isClimbing;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        originalGravity = rb.gravityScale;
    }

    void Update()
    {
        Keyboard keyboard = Keyboard.current;

        if (keyboard == null)
            return;

        horizontal = 0f;
        vertical = 0f;

        if (keyboard.aKey.isPressed ||
            keyboard.leftArrowKey.isPressed)
            horizontal = -1f;

        if (keyboard.dKey.isPressed ||
            keyboard.rightArrowKey.isPressed)
            horizontal = 1f;

        if (keyboard.wKey.isPressed ||
            keyboard.upArrowKey.isPressed)
            vertical = 1f;

        if (keyboard.sKey.isPressed ||
            keyboard.downArrowKey.isPressed)
            vertical = -1f;

        running = keyboard.leftShiftKey.isPressed;

        if (keyboard.spaceKey.wasPressedThisFrame)
            jumpRequested = true;

        if (nearLadder && vertical != 0f)
            isClimbing = true;

        if (keyboard.jKey.wasPressedThisFrame)
        {
            Attack();
        }

        UpdateAnimation();
    }

    void Attack()
    {
        if (animator != null && !isClimbing)
        {
            if (!animator.GetCurrentAnimatorStateInfo(0)
                .IsName("Knight_Attack"))
            {
                animator.SetTrigger("Attack");
            }
        }
    }

    void UpdateAnimation()
    {
        bool isMoving = Mathf.Abs(horizontal) > 0.01f;
        bool isJumping = !IsGrounded() && !isClimbing;

        if (animator != null)
        {
            animator.SetBool(
                "IsWalking",
                isMoving && !running &&
                !isClimbing && !isJumping
            );

            animator.SetBool(
                "IsRunning",
                isMoving && running &&
                !isClimbing && !isJumping
            );

            animator.SetBool("IsJumping", isJumping);

            animator.SetBool(
                "IsClimbing",
                isClimbing && Mathf.Abs(vertical) > 0.01f
            );
        }

        if (spriteRenderer != null)
        {
            if (horizontal > 0f)
                spriteRenderer.flipX = false;

            else if (horizontal < 0f)
                spriteRenderer.flipX = true;
        }
    }

    void FixedUpdate()
    {
        float speed = running ? runSpeed : walkSpeed;

        if (isClimbing)
        {
            rb.gravityScale = 0f;

            rb.linearVelocity = new Vector2(
                horizontal * walkSpeed,
                vertical * climbSpeed
            );

            if (jumpRequested)
            {
                isClimbing = false;
                rb.gravityScale = originalGravity;

                rb.linearVelocity = new Vector2(
                    horizontal * speed,
                    jumpForce
                );

                PlayJumpSound();
            }
        }
        else
        {
            rb.gravityScale = originalGravity;

            rb.linearVelocity = new Vector2(
                horizontal * speed,
                rb.linearVelocity.y
            );

            if (jumpRequested && IsGrounded())
            {
                rb.linearVelocity = new Vector2(
                    rb.linearVelocity.x,
                    jumpForce
                );

                PlayJumpSound();
            }
        }

        jumpRequested = false;
    }

    void PlayJumpSound()
    {
        if (jumpSound != null)
        {
            AudioSource.PlayClipAtPoint(
                jumpSound,
                Camera.main != null
                    ? Camera.main.transform.position
                    : transform.position,
                0.5f
            );
        }
    }

    bool IsGrounded()
    {
        BoxCollider2D box = GetComponent<BoxCollider2D>();

        RaycastHit2D[] hits = Physics2D.RaycastAll(
            new Vector2(
                box.bounds.center.x,
                box.bounds.min.y - 0.01f
            ),
            Vector2.down,
            0.15f
        );

        foreach (RaycastHit2D hit in hits)
        {
            if (hit.collider != box &&
                !hit.collider.isTrigger &&
                hit.normal.y > 0.5f)
                return true;
        }

        return false;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Ladder"))
            nearLadder = true;
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Ladder"))
        {
            nearLadder = false;
            isClimbing = false;
            rb.gravityScale = originalGravity;
        }
    }
}
