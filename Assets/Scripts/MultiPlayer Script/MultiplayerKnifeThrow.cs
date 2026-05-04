using UnityEngine;
using Photon.Pun;
using System.Collections;

public class MultiplayerKnifeThrow : MonoBehaviourPun
{
    public GameObject knifePrefab;
    public Transform spawnPoint;
    public float throwForce = 10f;

    [HideInInspector] public GameObject currentKnife;

    private bool gameOver = false;
    [HideInInspector] public bool canThrow = true;

    public bool isTopPlayer;

    private void Start()
    {
        if (!photonView.IsMine) return;

        if (isTopPlayer)
        {
            spawnPoint.rotation = Quaternion.Euler(0, 0, 180);  
        }
        SpawnKnife();
    }

    private void Update()
    {
        if (!photonView.IsMine || gameOver || currentKnife == null || !canThrow)
            return;

        if (Input.GetMouseButtonDown(0))
        {
            if (GameManager.Instance != null && GameManager.Instance.totalKnives > GameManager.Instance.usedKnives)
            {
                ThrowKnife();
            }
        }
    }

    public void SetGameOver()
    {
        gameOver = true;
    }

    public void SpawnKnife()
    {
        if (currentKnife != null) return;

        Vector3 startPosition = spawnPoint.position - new Vector3(0, 1f, 0);
        Quaternion knifeRotate = isTopPlayer ? Quaternion.Euler(0, 0, 180) : Quaternion.identity;
        GameObject knife = PhotonNetwork.Instantiate(knifePrefab.name, startPosition, Quaternion.identity);
        currentKnife = knife;

        Rigidbody2D rb = currentKnife.GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;

        SpriteRenderer sr = knife.GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            Color c = sr.color;
            c.a = 0f;
            sr.color = c;
        }

        StartCoroutine(FadeInAndSlideUp(knife, spawnPoint.position));
    }

    private void ThrowKnife()
    {
        if (currentKnife == null || !canThrow) return;

        canThrow = false;
        Rigidbody2D rb = currentKnife.GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.linearVelocity = isTopPlayer ? Vector2.down * throwForce : Vector2.up * throwForce;

        Invoke(nameof(SpawnKnife), 0.3f);
    }

    private IEnumerator FadeInAndSlideUp(GameObject knife, Vector3 targetPos)
    {
        float duration = 0.05f;
        float elapsed = 0f;

        SpriteRenderer sr = knife.GetComponent<SpriteRenderer>();
        Vector3 startPos = knife.transform.position;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.SmoothStep(0f, 1f, elapsed / duration);

            knife.transform.position = Vector3.Lerp(startPos, targetPos, t);

            if (sr != null)
            {
                Color c = sr.color;
                c.a = Mathf.Lerp(0f, 1f, t);
                sr.color = c;
            }

            yield return null;
        }

        knife.transform.position = targetPos;
        if (sr != null)
        {
            sr.color = new Color(sr.color.r, sr.color.g, sr.color.b, 1f);
        }
    }
}


//using UnityEngine;
//using System.Collections;

//public class MultiplayerKnifeThrow : MonoBehaviour
//{
//    public GameObject knifePrefab;
//    public Transform spawnPoint;
//    public float throwForce = 10f;

//    [HideInInspector] public GameObject currentKnife;

//    private bool gameOver = false;
//    [HideInInspector] public bool canThrow = true;


//    private void Start()
//    {
//        SpawnKnife();
//    }

//    private void Update()
//    {
//        if (gameOver || currentKnife == null || !canThrow)
//            return;

//        if (Input.GetMouseButtonDown(0))
//        {
//            if (GameManager.Instance != null && GameManager.Instance.totalKnives > GameManager.Instance.usedKnives)
//            {
//                ThrowKnife();
//            }

//        }
//    }

//    public void SetGameOver()
//    {
//        gameOver = true;
//    }

//    public void SpawnKnife()
//    {
//        if (currentKnife != null) return;

//        Vector3 startPosition = spawnPoint.position - new Vector3(0, 1f, 0);
//        GameObject knife = Instantiate(knifePrefab, startPosition, Quaternion.identity);

//        currentKnife = knife;

//        Rigidbody2D rb = currentKnife.GetComponent<Rigidbody2D>();
//        rb.bodyType = RigidbodyType2D.Kinematic; // Don't fall before being thrown
//        rb.linearVelocity = Vector2.zero;
//        rb.angularVelocity = 0f;

//        // Set transparent
//        SpriteRenderer sr = knife.GetComponent<SpriteRenderer>();
//        if (sr != null)
//        {
//            Color c = sr.color;
//            c.a = 0f;
//            sr.color = c;
//        }

//        StartCoroutine(FadeInAndSlideUp(knife, spawnPoint.position));
//    }
//    private void ThrowKnife()
//    {
//        if (currentKnife == null || !canThrow) return;

//        canThrow = false;
//        //GameObject knife = Instantiate(knifePrefab, spawnPoint.position, Quaternion.identity);
//        Rigidbody2D rb = currentKnife.GetComponent<Rigidbody2D>();
//        rb.bodyType = RigidbodyType2D.Dynamic;
//        rb.linearVelocity = Vector2.up * throwForce;

//        //currentKnife = null;
//        Invoke(nameof(SpawnKnife), 0.05f);
//    }

//    private IEnumerator FadeInAndSlideUp(GameObject knife, Vector3 targetPos)
//    {
//        float duration = 0.05f;
//        float elapsed = 0f;

//        SpriteRenderer sr = knife.GetComponent<SpriteRenderer>();
//        Vector3 startPos = knife.transform.position;

//        while (elapsed < duration)
//        {
//            elapsed += Time.deltaTime;
//            float t = Mathf.SmoothStep(0f, 1f, elapsed / duration);

//            knife.transform.position = Vector3.Lerp(startPos, targetPos, t);

//            if (sr != null)
//            {
//                Color c = sr.color;
//                c.a = Mathf.Lerp(0f, 1f, t);
//                sr.color = c;
//            }

//            yield return null;
//        }

//        knife.transform.position = targetPos;
//        if (sr != null)
//        {
//            sr.color = new Color(sr.color.r, sr.color.g, sr.color.b, 1f);
//        }
//    }
//}
