using UnityEngine;

public class BirdController : MonoBehaviour
{
    private PlayerInputActions inputActions;
    private Rigidbody2D rb;
    private bool isDead;
    private float maxRotation = 40f;
    private float minRotation = -40f;
    private float jumpForce = 5f;


    void Awake()
    {
        inputActions = new PlayerInputActions();
    }

    void OnEnable()
    {
        inputActions.Player.Enable();
    }

    void OnDisable()
    {
        inputActions.Player.Disable();
    }
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        if (inputActions.Player.Jump.WasPressedThisFrame())
        {
            Jump();
        }

        if (!isDead)
        {
            RotateBird();
        }
    }

    private void Jump()
    {
        if (rb.gravityScale == 0f)
        {
            rb.gravityScale = 1f;
        }
        rb.linearVelocity = Vector2.up * 5f;
    }
    private void RotateBird() {
        // Rotate up when going up and down when falling
        var rotation = rb.linearVelocity.y > 0 ? 
            Mathf.Lerp(0, maxRotation, rb.linearVelocity.y / jumpForce) :
            Mathf.Lerp(0, minRotation, -rb.linearVelocity.y / 10f);
        transform.rotation = Quaternion.Euler(0, 0, rotation);
    }
    public void Die()
    {
        isDead = true;
        rb.linearVelocity = Vector2.zero;
        rb.gravityScale = 0f;
    }
    public void ResetBird()
    {
        isDead = false;
        rb.linearVelocity = Vector2.zero;
        rb.gravityScale = 0f;
        transform.rotation = Quaternion.identity;
    }
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground") || collision.gameObject.CompareTag("Pipe"))
        {
            Die();
            GameManager.Instance.GameOver();
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("ScoreZone"))
        {
            collision.enabled = false;
            GameManager.Instance.AddScore();
        }
    }
}
