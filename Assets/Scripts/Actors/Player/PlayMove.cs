using UnityEngine;
using UnityEngine.InputSystem;

public class PlayMove : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] float moveSpeed = 10f;
    [SerializeField] float jumpSpeed = 15f; // Lực nhảy
    [SerializeField] float doubleJumpMultiplier = 1.2f; // nhảy lần 2 cao hơn 20%

    [Header("Detection Settings")]
    [SerializeField] BoxCollider2D feetCollider;
    [SerializeField] float coyoteTime = 0.2f; // thời gian "nhảy lò xo"
    [SerializeField] float jumpBufferTime = 0.2f;  // Thời gian chờ lệnh nhảy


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
        CheckJump(); // thực hiện nhảy ở update để Jump Buffer có tác dụng
        HandleAirAnimations();
    }

    void UpdateTimers()
    {
        // Coyote time: chỉ reset JumpCont khi thực sự hạ cánh ( vận tốc y <= 0)
        if (IsGrounded())
        {
            coyoteTimeCounter = coyoteTime;
            if (myRidibody.linearVelocity.y <= 0.1f)
            {
                jumpCount = 0; // Reset số lần nhảy khi chạm đất    
            }
            else
            {
                coyoteTimeCounter -= Time.deltaTime;
            }

            // Jump Buffer: Giảm thời gian chờ
            if (jumpBufferCounter > 0)
            {
                jumpBufferCounter -= Time.deltaTime;
            }

        }
    }

    bool IsGrounded()
    {
        // Chỉ kiểm tra va chạm với Layer Groud
        return feetCollider.IsTouchingLayers(LayerMask.GetMask("Ground"));
    }

    //Kiểm tra xem nhân vật có đang chạm đất không để reset số lần nhảy
    void CheckGrounded()
    {
        //Kiểm tra xem Collider có đang chạm vào Layer "Platforms" không
        if (IsGrounded() && (myRidibody.linearVelocity.y <= Mathf.Epsilon))
        {
            myAnimator.SetBool("IsJumping", false);
            myAnimator.SetBool("IsFalling", false);
        }
    }

    // Hàm thực hiện cú nhảy ( logic chính ) 
    void CheckJump()
    {
        if (jumpBufferCounter > 0)
        {
            // Nhảy lần 1: từ mật đất hoặc trong thời gian Coyote Time
            if (jumpCount == 0 && coyoteTimeCounter > 0)
            {
                ExecuteJump(jumpSpeed);
                myAnimator.SetBool("IsJumping", true);
            }
            // nhảy lần 2
            else if (jumpCount > 0 && jumpCount < 2)
            {
                ExecuteJump(jumpSpeed * doubleJumpMultiplier);
                myAnimator.SetTrigger("IsDoubleJumping");
            }
        }
    }

    void ExecuteJump(float force)
    {
        myRidibody.linearVelocity = new Vector2(myRidibody.linearVelocity.x, jumpSpeed);
        jumpCount++; // Tăng số lần nhảy lên
        jumpBufferCounter = 0f;
        coyoteTimeCounter = 0f; // Reset đẻ không nhảy lần 1 trên không

    }

    // Hàm OnJump tự động gọi khi nhấn jump ( space )
    void OnJump(InputValue value)
    {
        if (value.isPressed)
        {
            jumpBufferCounter = jumpBufferTime;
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

        // Bất kể nguyên nhân gì (nhảy hoặc nấm đẩy), hễ bay lên là hiện Jump
        if (myRidibody.linearVelocity.y > 0.1f)
        {
            myAnimator.SetBool("IsJumping", true);
            myAnimator.SetBool("IsFalling", false);
        }
        // Hễ rơi xuống là hiện Fall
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

        // chuyển animation run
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

    // Thêm vào trong class PlayMove
    public void Die()
    {
        Debug.Log("Player đã tử trận!");
        // Kích hoạt animation Hit của Player
        // GetComponent<Animator>().SetTrigger("Hit");

        // Khóa điều khiển
        this.enabled = false;
        GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
        GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Static;

        // Load lại màn chơi sau 1 giây
        Invoke("ReloadLevel", 1f);
    }

    void ReloadLevel()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
    }
}
