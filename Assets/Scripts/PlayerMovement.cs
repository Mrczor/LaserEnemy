using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerMovement : MonoBehaviour
{
    private float horizontal;
    private float speed = 8f;
    private float jumpingPower = 30f;
    private bool isFacingRight = true;

    // Platformdan dustukten sonra hala ziplanabilen sure (saniye)
    [SerializeField] private float coyoteTime = 0.1f;
    private float coyoteTimeCounter;

    [SerializeField] public Rigidbody2D rb;
    [SerializeField] private Transform groundCheck;
    [SerializeField] private LayerMask groundLayer;
    public bool IsPlaying = true;

    public TMP_Text lasttext;
    public TMP_Text text1;
    public TMP_Text text2;
    public Animator _animator;

    private void Start()
    {
        if(SceneManager.GetActiveScene().name == "lastScene")
        {
            IsPlaying = true;
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {    if (collision.CompareTag("last"))
        {
            lasttext.gameObject.SetActive(true);
            text1.gameObject.SetActive(false);
            text2.gameObject.SetActive(false);
        }
    }
        // Update is called once per frame
        void Update()
    {
        horizontal = Input.GetAxisRaw("Horizontal");

        if (IsPlaying)
        {
            _animator.SetFloat("speed", Mathf.Abs(horizontal));
        }
        
        bool grounded = IsGrounded();
        // Yukselirken sayaci doldurma, yoksa havada ikinci kez ziplanabilir
        if (grounded && rb.linearVelocity.y <= 0.1f)
        {
            coyoteTimeCounter = coyoteTime;
        }
        else
        {
            coyoteTimeCounter -= Time.deltaTime;
        }

        if (Input.GetButtonDown("Jump") && (grounded || coyoteTimeCounter > 0f) && IsPlaying)
        {
            coyoteTimeCounter = 0f;
            rb.linearVelocity = new(rb.linearVelocity.x, jumpingPower);
            _animator.SetBool("isJumping", true);
        }
        if(Input.GetButtonDown("Jump") && rb.linearVelocity.y > 0f)
        {
            rb.linearVelocity = new(rb.linearVelocity.x, rb.linearVelocity.y * 0.5f);
        }

        Flip();
        //if (IsGrounded() == true)
        //{
        //    _animator.SetBool("isJumping", false);
        //}
    }


    private void FixedUpdate()
    {
        if (IsPlaying)
        {
            rb.linearVelocity = new Vector2(horizontal * speed, rb.linearVelocity.y);
        }

    }

    private bool IsGrounded()
    {
        return Physics2D.OverlapCircle(groundCheck.position,0.2f,groundLayer);
    }
    private void Flip()
    {
        if (isFacingRight && horizontal < 0f || !isFacingRight && horizontal > 0f)
        {
            isFacingRight = !isFacingRight;
            Vector3 localScale = transform.localScale;
            localScale.x *= -1f;
            transform.localScale = localScale;
        }
    }
}
