using UnityEngine;
using Photon.Pun;
using System.Collections;

public class MultiplayerKnifeCollision : MonoBehaviourPun
{
    private BoxCollider2D knifeCollider;
    private bool hasFailed = false;

    private void Start()
    {
        knifeCollider = GetComponent<BoxCollider2D>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!photonView.IsMine || hasFailed)
            return;

        var thrower = FindAnyObjectByType<MultiplayerKnifeThrow>();
        bool isCurrentKnife = thrower != null && thrower.currentKnife == gameObject;

        if (collision.CompareTag("Knife") && isCurrentKnife)
        {
            hasFailed = true;

            Rigidbody2D rb = GetComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Dynamic;
            rb.linearVelocity = Vector2.zero;
            rb.gravityScale = 1;

            Vector2 direction = transform.position - collision.transform.position;
            Vector2 knockDirection = (direction.normalized + Vector2.up * 0.5f).normalized;
            rb.AddForce(knockDirection * 5f, ForceMode2D.Impulse);
            rb.AddTorque(10f, ForceMode2D.Impulse);

            Physics2D.IgnoreLayerCollision(gameObject.layer, LayerMask.NameToLayer("Log"), true);

            thrower.SetGameOver();
            StartCoroutine(DelayedGameOver());
        }
        else if (collision.CompareTag("Log"))
        {
            GetComponentInChildren<ParticleSystem>()?.Play();
            hasFailed = true;

            Rigidbody2D rb = GetComponent<Rigidbody2D>();
            rb.linearVelocity = Vector2.zero;
            rb.bodyType = RigidbodyType2D.Kinematic;
            transform.SetParent(collision.transform);

            knifeCollider.offset = new Vector2(knifeCollider.offset.x, -2.75f);
            knifeCollider.size = new Vector2(knifeCollider.size.x, 5f);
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
        var thrower = FindAnyObjectByType<MultiplayerKnifeThrow>();

        if (thrower != null && thrower.currentKnife == null && GameManager.Instance.usedKnives < GameManager.Instance.totalKnives)
        {
            thrower.canThrow = true;
            thrower.SpawnKnife();
        }
    }

    private IEnumerator DelayedGameOver()
    {
        yield return new WaitForSeconds(0.5f);
        GameManager.Instance?.GameOver();
        Time.timeScale = 0f;
        Destroy(gameObject, 2f);
    }
}