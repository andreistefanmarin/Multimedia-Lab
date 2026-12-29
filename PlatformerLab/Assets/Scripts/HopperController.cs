using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
public class HopperController : MonoBehaviour
{
    private static readonly int GroundedHash = Animator.StringToHash("IsGrounded");

    [Header("Hop")]
    [SerializeField] private float hopSpeedX = 3.5f;
    [SerializeField] private float hopSpeedY = 11f;
    [SerializeField] private float hopInterval = 1.4f;

    [Header("Sensors")]
    [SerializeField] private float groundCheckRadius = 0.15f;
    [SerializeField] private Vector2 landingCheckOffset = new Vector2(2f, 0.1f);
    [SerializeField] private float landingCheckDistance = 0.4f;
    [SerializeField] private Vector2 wallCheckOffset = new Vector2(0.45f, 0.5f);
    [SerializeField] private float wallCheckDistance = 1.2f;
    [SerializeField] private LayerMask groundLayer;

    [Header("Stomp")]
    [SerializeField] private float stompBounce = 10f;
    [SerializeField] private int stompPoints = 200;
    [SerializeField] private AudioClip stompClip;

    private Rigidbody2D rb;
    private BoxCollider2D col;
    private SpriteRenderer spriteRenderer;
    private Animator animator;
    private int direction = 1;
    private float hopTimer;
    private bool isGrounded;

    private Vector2 GroundOrigin => (Vector2)transform.position + new Vector2(0f, -0.05f);
    private Vector2 LandingOrigin => (Vector2)transform.position
        + new Vector2(landingCheckOffset.x * direction, landingCheckOffset.y);
    private Vector2 WallOrigin => (Vector2)transform.position
        + new Vector2(wallCheckOffset.x * direction, wallCheckOffset.y);

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<BoxCollider2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();

        spriteRenderer.flipX = direction > 0;   // Kenney characters face left; start facing right
        hopTimer = hopInterval;
    }

    void Update()
    {
        if (animator != null)
        {
            animator.SetBool(GroundedHash, isGrounded);
        }
    }

    void FixedUpdate()
    {
        isGrounded = Physics2D.OverlapCircle(GroundOrigin, groundCheckRadius, groundLayer) != null;

        if (!isGrounded || rb.linearVelocity.y > 0.1f) return;

        rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
        hopTimer -= Time.fixedDeltaTime;

        if (hopTimer <= 0f)
        {
            bool landingSafe = Physics2D.Raycast(
                LandingOrigin, Vector2.down, landingCheckDistance, groundLayer).collider != null;
            bool wallAhead = Physics2D.Raycast(
                WallOrigin, Vector2.right * direction, wallCheckDistance, groundLayer).collider != null;

            if (!landingSafe || wallAhead)
            {
                Flip();
            }

            rb.linearVelocity = new Vector2(direction * hopSpeedX, hopSpeedY);
            hopTimer = hopInterval;
        }
    }

    private void Flip()
    {
        direction *= -1;
        spriteRenderer.flipX = direction > 0;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.collider.CompareTag("Player")) return;

        if (collision.transform.position.y > col.bounds.center.y)
        {
            Rigidbody2D playerBody = collision.rigidbody;
            playerBody.linearVelocity = new Vector2(playerBody.linearVelocity.x, stompBounce);
            GameManager.Instance.AddScore(stompPoints);
            if (AudioManager.Instance != null) AudioManager.Instance.PlaySfx(stompClip);
            Destroy(gameObject);
        }
        else
        {
            GameManager.Instance.PlayerDied();
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(GroundOrigin, groundCheckRadius);

        Gizmos.color = Color.green;
        Gizmos.DrawLine(LandingOrigin, LandingOrigin + Vector2.down * landingCheckDistance);

        Gizmos.color = Color.red;
        Gizmos.DrawLine(WallOrigin, WallOrigin + Vector2.right * direction * wallCheckDistance);
    }
}