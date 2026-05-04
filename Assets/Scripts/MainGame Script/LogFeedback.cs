using UnityEngine;

public class LogFeedback : MonoBehaviour
{
    private Vector3 originalPosition;
    private SpriteRenderer spriteRenderer;
    //private Material logMaterial;

    [SerializeField] private float bounceAmount = 0.2f;
    [SerializeField] private float bounceTime = 0.1f;
    [SerializeField] private Color flashColor = Color.white;
    [SerializeField] private float flashDuration = 0.1f;

    void Start()
    {
        originalPosition = transform.position;
        spriteRenderer = GetComponent<SpriteRenderer>();
        //logMaterial = spriteRenderer.material;
    }

    public void PlayFeedBack()
    {
        StopAllCoroutines();
        StartCoroutine(Bounce());
        StartCoroutine(Flash());

    }

    private System.Collections.IEnumerator Bounce()
    {
        transform.position = originalPosition + Vector3.up * bounceAmount;
        yield return new WaitForSeconds(bounceTime);

        transform.position = originalPosition;
    }

    private System.Collections.IEnumerator Flash()
    {
        Debug.Log("Flash Triggerd");
        Color originalColor = spriteRenderer.color;
        spriteRenderer.color = flashColor;
        //logMaterial.SetColor("_EmissionColor", flashColor * 2f);
        yield return new WaitForSeconds(flashDuration);

        //logMaterial.SetColor("_EmissionColor", Color.black);
        spriteRenderer.color = originalColor;
    }

}
