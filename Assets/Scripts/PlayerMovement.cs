using UnityEngine;

public class PlayerMovement : MonoBehaviour
{

    private float horizontalInput;
    [SerializeField] private float moveSpeed = 5f;
    private bool isFacingRight = false;
    [SerializeField] private float jumpPower = 5f;
    bool isJumping = false;
    private Animator animator;
    Rigidbody2D rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        horizontalInput = Input.GetAxis("Horizontal");
        FlipSprite();

        if(Input.GetButtonDown("Jump")&& !isJumping)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpPower);
            isJumping = true;
            animator.SetBool("IsJumping",isJumping);
        }
    }
    private void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(horizontalInput * moveSpeed * Time.fixedDeltaTime, rb.linearVelocity.y);
        animator.SetFloat("Speed", Mathf.Abs(rb.linearVelocity.x));
    }

    void FlipSprite()
    {
        if(isFacingRight && horizontalInput >0f || !isFacingRight && horizontalInput <0f)
        {
            isFacingRight = !isFacingRight;
            Vector3 ls = transform.localScale;
            ls.x *= -1f;
            transform.localScale = ls;
        }
    }

  

    private void OnTriggerEnter2D(Collider2D collision)
    {
        
        isJumping = false;
        animator.SetBool("IsJumping", isJumping);
        
    }

}
