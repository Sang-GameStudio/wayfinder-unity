using UnityEngine;
using UnityEngine.InputSystem;

public class PlayMove : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] float moveSpeed = 10f;
    [SerializeField] float jumpSpeed = 15f;
    [SerializeField] float doubleJumpMultiplier = 1.2f; // nhảy lần 2 cao hơn 20%

    [Header("Detection Settings")]
    [SerializeField] BoxCollider2D feetCollider;
    [SerializeField] float coyoteTime = 0.2f;
    [SerializeField] float jumpBufferTime = 0.2f;


    // Khai báo các biến hỗ trợ logic
    float coyoteTimeCounter;
    float jumpBufferCounter;
    int jumpCount = 0;

    Vector2 moveInput;
    Rigidbody2D myRidibody;
    Animator myAnimator;

    void Start()
    {
        myRidibody = GetComponent<Rigidbody2D>();
        myAnimator = GetComponent<Animator>();
    }

    void Update()
    {
        UpdateTimers();
        Run();
        FlipScript();
        CheckJump();
        HandleAirAnimations();
    }

    void UpdateTimers()
    {
        // SỬA TẠI ĐÂY: Tách biệt logic Grounded và logic đếm ngược trên không
        if (IsGrounded())
        {
            // Khi chạm đất và tốc độ rơi gần như bằng 0 thì reset số lần nhảy
            if (myRidibody.linearVelocity.y <= 0.1f)
            {
                coyoteTimeCounter = coyoteTime; // Giữ đầy thanh Coyote Time khi đi trên đất
                jumpCount = 0;
            }
        }
        else
        {
            // Khi rời mặt đất (rơi tự do hoặc nhảy), thời gian Coyote Time bắt đầu đếm lùi
            coyoteTimeCounter -= Time.deltaTime;
        }

        // SỬA TẠI ĐÂY: Jump Buffer phải luôn luôn đếm ngược bất kể đang ở đâu
        if (jumpBufferCounter > 0)
        {
            jumpBufferCounter -= Time.deltaTime;
        }
    }

    bool IsGrounded()
    {
        return feetCollider.IsTouchingLayers(LayerMask.GetMask("Ground"));
    }

    void CheckJump()
    {
        if (jumpBufferCounter > 0)
        {
            // Nhảy lần 1: Có thể nhảy nếu còn trong thời gian Coyote Time (kể cả vừa rời đất)
            if (jumpCount == 0 && coyoteTimeCounter > 0)
            {
                ExecuteJump(jumpSpeed);
                myAnimator.SetBool("IsJumping", true);
            }
            // Nhảy lần 2 (Double Jump): Phải ở trên không và chưa nhảy quá số lần cho phép
            else if (jumpCount > 0 && jumpCount < 2)
            {
                ExecuteJump(jumpSpeed * doubleJumpMultiplier);
                myAnimator.SetTrigger("IsDoubleJumping");
            }
        }
    }

    void ExecuteJump(float force)
    {
        // SỬA TẠI ĐÂY: Sử dụng biến 'force' được truyền vào thay vì cố định 'jumpSpeed'
        myRidibody.linearVelocity = new Vector2(myRidibody.linearVelocity.x, force);

        jumpCount++;
        jumpBufferCounter = 0f; // Reset ngay sau khi đã thực hiện nhảy
        coyoteTimeCounter = 0f; // Khóa Coyote Time để không ăn lận nhảy lần 1 trên không
    }

    void OnJump(InputValue value)
    {
        if (value.isPressed)
        {
            jumpBufferCounter = jumpBufferTime; // Kích hoạt bộ đệm chờ nhảy
        }
    }

    void HandleAirAnimations()
    {
        if (IsGrounded() && Mathf.Abs(myRidibody.linearVelocity.y) < 0.1f)
        {
            myAnimator.SetBool("IsJumping", false);
            myAnimator.SetBool("IsFalling", false);
            return;
        }

        if (myRidibody.linearVelocity.y > 0.1f)
        {
            myAnimator.SetBool("IsJumping", true);
            myAnimator.SetBool("IsFalling", false);
        }
        else if (myRidibody.linearVelocity.y < -0.1f)
        {
            myAnimator.SetBool("IsFalling", true);
            myAnimator.SetBool("IsJumping", false);
        }
    }

    void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }

    void Run()
    {
        myRidibody.linearVelocity = new Vector2(moveInput.x * moveSpeed, myRidibody.linearVelocity.y);
        bool hasRunning = Mathf.Abs(myRidibody.linearVelocity.x) > Mathf.Epsilon;
        myAnimator.SetBool("IsRunning", hasRunning);
    }

    void FlipScript()
    {
        bool hasHorizontalSpeed = Mathf.Abs(myRidibody.linearVelocity.x) > Mathf.Epsilon;
        if (hasHorizontalSpeed)
        {
            transform.localScale = new Vector2(Mathf.Sign(myRidibody.linearVelocity.x), 1f);
        }
    }

    public void Die()
    {
        Debug.Log("Player đã tử trận!");
        this.enabled = false;
        GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
        GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Static;
        Invoke("ReloadLevel", 1f);
    }

    void ReloadLevel()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
    }
}