using UnityEngine;

public class BlueBirdAI : Enemy
{
    [Header("Patrol Settings")]
    [SerializeField] float moveSpeed = 3f;
    [SerializeField] float patrolRange = 5f; // Khoảng cách bay sang mỗi bên tính từ tâm
    [SerializeField] bool isSpriteFacingRight = false; // BlueBird trong ảnh nhìn TRÁI nên để false
    [SerializeField] bool randomizeStart = true;

    private Vector3 startPosition;
    private int walkDirection = 1; // 1: Phải, -1: Trái

    protected override void Start()
    {
        base.Start();
        rb.gravityScale = 0; // Chim không rơi
        startPosition = transform.position; // Lưu vị trí gốc làm tâm

        if (randomizeStart)
        {
            walkDirection = Random.value > 0.5f ? 1 : -1;
        }
        else
        {
            walkDirection = 1;
        }

        UpdateSpriteDirection();
    }

    void Update()
    {
        PatrolLogic();
    }

    void PatrolLogic()
    {
        // 1. Tính toán khoảng cách hiện tại so với tâm (điểm bắt đầu)
        float distanceFromStart = transform.position.x - startPosition.x;

        // 2. Nếu bay quá phạm vi bên phải (phạm vi dương)
        if (distanceFromStart >= patrolRange && walkDirection == 1)
        {
            Flip();
        }
        // 3. Nếu bay quá phạm vi bên trái (phạm vi âm)
        else if (distanceFromStart <= -patrolRange && walkDirection == -1)
        {
            Flip();
        }

        // 4. Luôn bay thẳng theo hướng hiện tại
        rb.linearVelocity = new Vector2(moveSpeed * walkDirection, 0);
    }

    void Flip()
    {
        walkDirection *= -1;
        UpdateSpriteDirection();
    }

    void UpdateSpriteDirection()
    {
        // Đồng bộ hướng nhìn của Sprite với hướng di chuyển
        float scaleX = isSpriteFacingRight ? walkDirection : -walkDirection;
        transform.localScale = new Vector3(scaleX, 1f, 1f);
    }

    // --- Giữ nguyên hàm OnCollisionEnter2D và Die của bạn ---
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            if (collision.GetContact(0).normal.y < -0.5f)
            {
                animator.SetTrigger("IsHitting");
                animator.SetBool("IsFlying", false);
                collision.gameObject.GetComponent<Rigidbody2D>().linearVelocity = new Vector2(collision.gameObject.GetComponent<Rigidbody2D>().linearVelocity.x, 10f);
                rb.linearVelocity = Vector2.zero;
                GetComponent<Collider2D>().enabled = false;
                Invoke("Die", 0.5f);
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        // Vẽ một đường màu xanh lá cây thể hiện quãng đường bay
        Gizmos.color = Color.green;
        Vector3 pos = (Application.isPlaying) ? startPosition : transform.position;
        Gizmos.DrawLine(pos + Vector3.left * patrolRange, pos + Vector3.right * patrolRange);
    }
}