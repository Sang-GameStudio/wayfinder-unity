using UnityEngine;

public class TurtleAI : Enemy
{
    private enum TurtleState { Safe, Dangerous, Hiding }

    [Header("Cycle Settings")]
    [SerializeField] float noSpikesDuration = 3f;   // Thời gian an toàn (idle_02)
    [SerializeField] float withSpikesDuration = 3f; // Thời gian giữ gai (idle_01)
    [SerializeField] float transitionDuration = 0.5f; // Thời gian chạy animation (spikesOut/spikesIn)

    private TurtleState currentState = TurtleState.Safe;
    private float stateTimer;

    protected override void Start()
    {
        base.Start();
        // Reset rùa về trạng thái an toàn ban đầu
        currentState = TurtleState.Safe;
        stateTimer = noSpikesDuration;

        // Đảm bảo Body Type là Dynamic để rùa nằm trên mặt đất
        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;

        animator.SetBool("IsSpikesOutting", false);
    }

    void Update()
    {
        if (stateTimer > 0)
            stateTimer -= Time.deltaTime;

        if (stateTimer <= 0)
        {
            UpdateState();
        }
    }

    void UpdateState()
    {
        switch (currentState)
        {
            case TurtleState.Safe:
                // Từ Safe -> Bắt đầu mọc gai (Dangerous)
                currentState = TurtleState.Dangerous;
                animator.SetBool("IsSpikesOutting", true);
                // Đợi thời gian mọc gai + thời gian giữ gai
                stateTimer = transitionDuration + withSpikesDuration;
                break;

            case TurtleState.Dangerous:
                // Hết thời gian giữ gai -> Bắt đầu thu gai (Hiding)
                currentState = TurtleState.Hiding;
                animator.SetBool("IsSpikesOutting", false);
                // Vẫn tính là nguy hiểm trong lúc đang thu gai
                stateTimer = transitionDuration;
                break;

            case TurtleState.Hiding:
                // Thu gai xong -> Quay lại Safe
                currentState = TurtleState.Safe;
                stateTimer = noSpikesDuration;
                break;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            ContactPoint2D contact = collision.GetContact(0);
            var playerMove = collision.gameObject.GetComponent<PlayMove>();

            // 1. Trạng thái NGUY HIỂM (Đang mọc gai, đang giữ gai, hoặc đang thu gai)
            if (currentState == TurtleState.Dangerous || currentState == TurtleState.Hiding)
            {
                // Có gai -> Chạm đâu cũng chết
                if (playerMove != null) playerMove.Die();
            }
            // 2. Trạng thái AN TOÀN (idle_02)
            else
            {
                // Nếu nhảy từ trên xuống -> Rùa chết
                if (contact.normal.y < -0.5f)
                {
                    HitByPlayer(collision.gameObject);
                }
                // Nếu chạm ngang hoặc dưới -> Player vẫn chết
                else
                {
                    if (playerMove != null) playerMove.Die();
                }
            }
        }
    }

    void HitByPlayer(GameObject player)
    {
        animator.SetTrigger("IsHitting");

        Rigidbody2D playerRb = player.GetComponent<Rigidbody2D>();
        if (playerRb != null)
        {
            playerRb.linearVelocity = new Vector2(playerRb.linearVelocity.x, 12f);
        }

        GetComponent<Collider2D>().enabled = false;
        this.enabled = false;
        Invoke("Die", 0.5f);
    }
}