using UnityEngine;

public class ChickenAI : Enemy
{
    [Header("Detection Settings")]
    [SerializeField] float detectionRange = 5f;
    [SerializeField] float maxDetectionHeight = 2f; // Chỉ phát hiện nếu Player không quá cao/thấp
    [SerializeField] LayerMask playerLayer;
    [SerializeField] LayerMask groundLayer;
    [SerializeField] Transform wallCheck;
    [SerializeField] bool isSpriteFacingRight = false;

    [Header("Movement Settings")]
    [SerializeField] float moveSpeed = 4f;

    private bool isChasing = false;
    private Transform playerTransform;
    private int currentDir = 1;

    protected override void Start()
    {
        base.Start();
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null) playerTransform = player.transform;
    }

    void Update()
    {
        if (playerTransform == null) return;

        // 1. Kiểm tra khoảng cách theo phương ngang và phương dọc riêng biệt
        float xDistance = Mathf.Abs(transform.position.x - playerTransform.position.x);
        float yDistance = Mathf.Abs(transform.position.y - playerTransform.position.y);

        if (xDistance <= detectionRange && yDistance <= maxDetectionHeight)
        {
            isChasing = true;
        }
        else
        {
            isChasing = false;
        }

        HandleMovement();
    }

    // void HandleMovement()
    // {
    //     if (isChasing)
    //     {
    //         // Xác định hướng về phía Player
    //         int moveDir = (playerTransform.position.x > transform.position.x) ? 1 : -1;

    //         // 2. KIỂM TRA THÔNG MINH: Vực và Tường
    //         bool isFrontGrounded = Physics2D.Raycast(wallCheck.position, Vector2.down, 0.5f, groundLayer);
    //         bool isHittingWall = Physics2D.Raycast(wallCheck.position, Vector2.right * moveDir, 0.2f, groundLayer);

    //         if (isFrontGrounded && !isHittingWall)
    //         {
    //             animator.SetBool("IsRunning", true);
    //             rb.linearVelocity = new Vector2(moveDir * moveSpeed, rb.linearVelocity.y);
    //             UpdateFacing(moveDir);
    //         }
    //         else
    //         {
    //             // Dừng lại nếu gặp vực hoặc tường dù đang muốn đuổi theo
    //             StopMoving();
    //             // Vẫn quay mặt về phía player để "nhìn"
    //             UpdateFacing(moveDir);
    //         }
    //     }
    //     else
    //     {
    //         StopMoving();
    //     }
    // }

    void HandleMovement()
    {
        if (isChasing)
        {
            int moveDir = (playerTransform.position.x > transform.position.x) ? 1 : -1;

            // Bắn tia kiểm tra (Tăng độ dài tia xuống 0.7f để chắc chắn chạm đất)
            bool isFrontGrounded = Physics2D.Raycast(wallCheck.position, Vector2.down, 0.7f, groundLayer);
            bool isHittingWall = Physics2D.Raycast(wallCheck.position, Vector2.right * moveDir, 0.3f, groundLayer);

            // Vẽ tia Debug để bạn dễ kiểm tra trong Scene
            Debug.DrawRay(wallCheck.position, Vector2.down * 0.7f, isFrontGrounded ? Color.green : Color.red);
            Debug.DrawRay(wallCheck.position, Vector2.right * moveDir * 0.3f, isHittingWall ? Color.red : Color.green);

            if (isFrontGrounded && !isHittingWall)
            {
                animator.SetBool("IsRunning", true);
                rb.linearVelocity = new Vector2(moveDir * moveSpeed, rb.linearVelocity.y);
                UpdateFacing(moveDir);
            }
            else
            {
                // Nếu thấy vực hoặc tường -> Dừng lại
                StopMoving();
                UpdateFacing(moveDir);
            }
        }
        else
        {
            StopMoving();
        }
    }

    void StopMoving()
    {
        animator.SetBool("IsRunning", false);
        rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
    }

    void UpdateFacing(int dir)
    {
        float scaleX = isSpriteFacingRight ? dir : -dir;
        transform.localScale = new Vector3(scaleX, 1f, 1f);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            if (collision.GetContact(0).normal.y < -0.5f)
            {
                DieByJump(collision.gameObject);
            }
            else
            {
                var playerMove = collision.gameObject.GetComponent<PlayMove>();
                if (playerMove != null)
                {
                    // playerMove.Die();
                }
            }
        }
    }

    void DieByJump(GameObject player)
    {
        animator.SetBool("IsRunning", false);
        animator.SetTrigger("IsHitting");
        player.GetComponent<Rigidbody2D>().linearVelocity = new Vector2(player.GetComponent<Rigidbody2D>().linearVelocity.x, 10f);
        rb.bodyType = RigidbodyType2D.Kinematic;
        GetComponent<Collider2D>().enabled = false;
        this.enabled = false;
        Invoke("Die", 0.5f);
    }


}