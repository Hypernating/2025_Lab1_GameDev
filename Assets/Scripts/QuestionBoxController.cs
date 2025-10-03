using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class QuestionBoxController : MonoBehaviour
{
    // References
    private GameObject questionBoxChild;
    private GameObject coinChild;
    private Animator coinAnimator;
    private SpringJoint2D springJoint;
    private Rigidbody2D boxRigidbody;

    // Audio
    public AudioSource boxAudioSource;
    public AudioClip coinSpawnSound;

    // State
    private bool isDisabled = false;
    public Sprite disabledBoxSprite; // Drag the "used" box sprite here
    private SpriteRenderer boxSpriteRenderer;

    void Start()
    {
        // Find children
        questionBoxChild = transform.Find("NiceBlock1").gameObject; // Fix this to reuse on others
        coinChild = transform.Find("Coin").gameObject;

        // Get components from Question-Box child
        springJoint = questionBoxChild.GetComponent<SpringJoint2D>();
        boxRigidbody = questionBoxChild.GetComponent<Rigidbody2D>();
        boxSpriteRenderer = questionBoxChild.GetComponent<SpriteRenderer>();

        // Get coin animator
        coinAnimator = coinChild.GetComponent<Animator>();

        // Hide coin initially
        coinChild.SetActive(false);

        // Setup spring joint
        if (springJoint != null)
        {
            springJoint.connectedAnchor = questionBoxChild.transform.position;
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (isDisabled) return;

        if (collision.gameObject.CompareTag("Player"))
        {
            // Check if hit from below
            Vector2 contactNormal = collision.GetContact(0).normal;

            // Normal pointing down means Mario hit from below
            if (contactNormal.y < -0.5f)
            {
                ActivateBox();
            }
        }
    }

    void ActivateBox()
    {
        // Bounce the box
        if (boxRigidbody != null)
        {
            boxRigidbody.bodyType = RigidbodyType2D.Dynamic;
            boxRigidbody.AddForce(Vector2.up * 5f, ForceMode2D.Impulse);
        }

        // Spawn and animate coin
        coinChild.SetActive(true);
        coinAnimator.SetTrigger("onHit"); // Trigger coin spawn animation

        // Disable box after use
        StartCoroutine(DisableBox());
    }

    IEnumerator DisableBox()
    {
        // Wait for bounce to complete
        yield return new WaitForSeconds(0.5f);

        // Stop physics
        boxRigidbody.bodyType = RigidbodyType2D.Static;
        boxRigidbody.linearVelocity = Vector2.zero;

        // Change sprite to disabled version
        if (disabledBoxSprite != null)
        {
            boxSpriteRenderer.sprite = disabledBoxSprite;
        }

        // Mark as disabled
        isDisabled = true;

        // Disable spring joint
        if (springJoint != null)
        {
            springJoint.enabled = false;
        }
    }

    // Called by Animation Event when coin lands
    public void PlayCoinSound()
    {
        if (boxAudioSource != null && coinSpawnSound != null)
        {
            boxAudioSource.PlayOneShot(coinSpawnSound);
        }
    }
}