using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    private float originalX;
    private float maxOffset = 5.0f;
    private float enemyPatroltime = 2.0f;
    private int moveRight = -1;
    private Vector2 velocity;
    private Rigidbody2D enemyBody;
    public Vector3 startPosition = new Vector3(0.0f, 0.0f, 0.0f);

    private bool isStomped = false;
    private Animator goombaAnimator;
    private SpriteRenderer goombaSprite;

    void Start()
    {
        enemyBody = GetComponent<Rigidbody2D>();
        goombaAnimator = GetComponent<Animator>();
        goombaSprite = GetComponent<SpriteRenderer>();

        // Store starting position
        startPosition = transform.localPosition;
        originalX = transform.position.x;

        ComputeVelocity();
    }

    void ComputeVelocity()
    {
        velocity = new Vector2((moveRight) * maxOffset / enemyPatroltime, 0);
    }

    void Movegoomba()
    {
        enemyBody.MovePosition(enemyBody.position + velocity * Time.fixedDeltaTime);
    }

    void FixedUpdate()
    {
        // Only move if not stomped
        if (!isStomped)
        {
            if (Mathf.Abs(enemyBody.position.x - originalX) < maxOffset)
            {
                // move goomba
                Movegoomba();
            }
            else
            {
                // change direction
                moveRight *= -1;
                ComputeVelocity();
                Movegoomba();
            }
        }
    }

    // Called when Mario stomps on this Goomba
    public void GetStomped()
    {
        if (isStomped) return; // Prevent multiple stomps

        isStomped = true;

        // Stop movement
        enemyBody.linearVelocity = Vector2.zero;

        // Play squished animation (if you have one)
        if (goombaAnimator != null)
        {
            goombaAnimator.SetTrigger("stomped");
        }

        // Disable the entire GameObject instead of destroying
        StartCoroutine(DisableAfterDelay(0.5f));
    }

    private System.Collections.IEnumerator DisableAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        gameObject.SetActive(false);
    }

    // Called by GameManager's gameRestart event
    public void GameRestart()
    {
        gameObject.SetActive(true);
        // Reset position
        transform.localPosition = startPosition;
        originalX = transform.position.x;

        // Reset movement
        moveRight = -1;
        ComputeVelocity();

        // Reset stomped state
        isStomped = false;

        // Re-enable collider if it was disabled
        GetComponent<Collider2D>().enabled = true;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("Goomba collided with: " + other.gameObject.name);
    }
}