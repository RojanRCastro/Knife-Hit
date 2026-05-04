using System.Collections;
using UnityEngine;

public class KnifeCollision : MonoBehaviour
{
    private BoxCollider2D knifeCollider;

    private bool hasFaild = false;

    private void Start()
    {
        knifeCollider = GetComponent<BoxCollider2D>();
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        var thrower = FindAnyObjectByType<KnifeThrow>();

        bool isCurrentKnife = thrower != null && thrower.currentKnife == gameObject;

        if (collision.CompareTag("Knife") && !hasFaild && isCurrentKnife)
        {
            hasFaild = true;
            Debug.Log("gameOver");

            // Enable dynamic physics to allow knockback
            Rigidbody2D rb = GetComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Dynamic;
            rb.linearVelocity = Vector2.zero;
            rb.gravityScale = 1;

            // Knock the knife back with some upward and sideways force
            Vector2 direction = transform.position - collision.transform.position;
            Vector2 knockDirection = (direction.normalized + Vector2.up * 0.5f).normalized;
            rb.AddForce(knockDirection * 5f, ForceMode2D.Impulse);

            // Add rotation for a nice spin effect
            rb.AddTorque(10f, ForceMode2D.Impulse);

            Physics2D.IgnoreLayerCollision(gameObject.layer, LayerMask.NameToLayer("Log"), true);

            // Disable further throwing
            thrower.SetGameOver();

            // Call GameOver after a short delay to let the effect play
            StartCoroutine(DelayedGameOver());
        }

        else if (collision.CompareTag("Log") && !hasFaild)
        {
            GetComponentInChildren<ParticleSystem>().Play();
            hasFaild = true;

            Rigidbody2D rb = GetComponent<Rigidbody2D>();
            
            rb.linearVelocity = Vector2.zero;
            rb.bodyType = RigidbodyType2D.Kinematic;
            transform.SetParent(collision.transform);

            knifeCollider.offset = new Vector2(knifeCollider.offset.x, -2.75f);
            knifeCollider.size = new Vector2(knifeCollider.size.x, 5f);

            // offset the knife slightly into the log for visual depth
            transform.position += Vector3.up * 0.2f;

            collision.GetComponent<LogFeedback>()?.PlayFeedBack();

            GameManager.Instance?.KnifeHit();

            thrower.currentKnife = null;
            thrower.canThrow = false;
            Invoke(nameof(AllowNextThrow), 0f);
        }
    }

    private void AllowNextThrow()
    {
        var thrower = FindAnyObjectByType<KnifeThrow>();

        if (thrower != null && thrower.currentKnife == null && GameManager.Instance.usedKnives < GameManager.Instance.totalKnives) // Prevent double spawn
        {
            thrower.canThrow = true;
            thrower.SpawnKnife();
        }
    }

    private IEnumerator DelayedGameOver()
    {
        yield return new WaitForSeconds(0.5f); // Wait for knock-off to finish

        GameManager.Instance?.GameOver();
        Time.timeScale = 0f; // Pause the game after knock-off

        Destroy(gameObject, 2f);
    }
}
