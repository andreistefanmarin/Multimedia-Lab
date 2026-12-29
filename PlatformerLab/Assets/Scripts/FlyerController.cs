using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
public class FlyerController : MonoBehaviour
{
    [Header("Flight")]
    [SerializeField] private Vector2 moveOffset = new Vector2(5f, 0f);
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private float bobHeight = 0.25f;
    [SerializeField] private float bobSpeed = 4f;

    [Header("Stomp")]
    [SerializeField] private float stompBounce = 10f;
    [SerializeField] private int stompPoints = 150;
    [SerializeField] private AudioClip stompClip;

    private Rigidbody2D rb;
    private BoxCollider2D col;
    private SpriteRenderer spriteRenderer;
    private Vector2 startPos;
    private Vector2 endPos;
    private Vector2 basePos;
    private bool movingToEnd = true;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<BoxCollider2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        startPos = transform.position;
        endPos = startPos + moveOffset;
        basePos = startPos;

        if (Mathf.Abs(moveOffset.x) > 0.001f)
        {
            spriteRenderer.flipX = moveOffset.x > 0f;
        }
    }

    void FixedUpdate()
    {
        Vector2 target = movingToEnd ? endPos : startPos;
        Vector2 nextBase = Vector2.MoveTowards(basePos, target, moveSpeed * Time.fixedDeltaTime);

        float dx = nextBase.x - basePos.x;
        if (Mathf.Abs(dx) > 0.001f)
        {
            spriteRenderer.flipX = dx > 0f;
        }

        basePos = nextBase;

        if (Vector2.Distance(basePos, target) < 0.01f)
        {
            movingToEnd = !movingToEnd;
        }

        float bob = Mathf.Sin(Time.fixedTime * bobSpeed) * bobHeight;
        rb.MovePosition(basePos + new Vector2(0f, bob));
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
        Vector2 from = Application.isPlaying ? startPos : (Vector2)transform.position;
        Vector2 to = from + moveOffset;

        Gizmos.color = Color.cyan;
        Gizmos.DrawLine(from, to);
        Gizmos.DrawWireSphere(from, 0.15f);
        Gizmos.DrawWireSphere(to, 0.15f);
    }
}