using UnityEngine;

public class LogSplit : MonoBehaviour
{
    public float splitForce = 3f;
    public float destroyAfter = 2f;

    public Rigidbody2D leftHalf;
    public Rigidbody2D rightHalf;

    void Start()
    {
        // Push the halves away from center
        if (leftHalf != null)
            leftHalf.AddForce(Vector2.left * splitForce, ForceMode2D.Impulse);

        if (rightHalf != null)
            rightHalf.AddForce(Vector2.right * splitForce, ForceMode2D.Impulse);

        Destroy(gameObject, destroyAfter);
    }
}
