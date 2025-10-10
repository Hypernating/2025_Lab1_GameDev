using UnityEngine;

public class GoombaStomper : MonoBehaviour
{
    // Only reference to GameManager
    private GameManager gameManager;

    // Detection settings
    public Vector3 boxSize = new Vector3(1f, 0.1f, 1f);
    public float maxDistance = 0.5f;
    public LayerMask enemyLayer;

    private Rigidbody2D marioBody;
    private bool canStompCheck = false;

    void Start()
    {
        // Find GameManager in the scene
        gameManager = GameObject.FindGameObjectWithTag("Manager").GetComponent<GameManager>();

        if (gameManager == null)
        {
            Debug.LogError("GameManager not found! Make sure it has the 'Manager' tag.");
        }

        marioBody = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        // Enable stomp checking when Mario is falling (negative Y velocity)
        if (marioBody.linearVelocity.y < -0.1f)
        {
            canStompCheck = true;
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // Check if Mario stomped on a Goomba from above
        if (other.gameObject.CompareTag("Enemy") && canStompCheck)
        {
            // Check if Mario is above the Goomba (stomping, not side collision)
            if (transform.position.y > other.transform.position.y)
            {
                Debug.Log("Goomba stomped!");

                // Increase score through GameManager
                gameManager.IncreaseScore(1);

                // Make Mario bounce a little after stomping
                marioBody.linearVelocity = new Vector2(marioBody.linearVelocity.x, 5f);

                // Tell the Goomba it got stomped
                EnemyMovement enemy = other.GetComponent<EnemyMovement>();
                if (enemy != null)
                {
                    enemy.GetStomped();
                }

                // Reset stomp check
                canStompCheck = false;
            }
        }
    }

    void OnCollisionEnter2D(Collision2D col)
    {
        // Reset stomp check when landing on ground
        if (col.gameObject.CompareTag("Ground"))
        {
            canStompCheck = false;
        }
    }

    // Helper to visualize stomp detection area
    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(transform.position - transform.up * maxDistance, boxSize);
    }
}