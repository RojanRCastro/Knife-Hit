//using UnityEngine;
//using Photon.Pun;

//public class LogRotator : MonoBehaviourPunCallbacks, IPunObservable
//{
//    private float currentSpeed;
//    private float targetSpeed;
//    private float changeTimer;

//    [SerializeField] private float minSpeed = 50f;
//    [SerializeField] private float maxSpeed = 200f;
//    [SerializeField] private float changeInterval = 1.5f;

//    private void Start()
//    {
//        if (PhotonNetwork.IsMasterClient)
//        {
//            PickNewRotation(); // Only master controls
//        }
//    }

//    private void Update()
//    {
//        // Only MasterClient changes rotation values
//        if (PhotonNetwork.IsMasterClient)
//        {
//            changeTimer -= Time.deltaTime;
//            if (changeTimer <= 0f)
//            {
//                PickNewRotation();
//            }

//            currentSpeed = Mathf.Lerp(currentSpeed, targetSpeed, Time.deltaTime * 2f);
//        }

//        // Apply rotation on all clients
//        transform.Rotate(0, 0, currentSpeed * Time.deltaTime);
//    }

//    private void PickNewRotation()
//    {
//        float direction = Random.value > 0.5f ? 1f : -1f;
//        float speed = Random.Range(minSpeed, maxSpeed);

//        targetSpeed = direction * speed;
//        changeTimer = Random.Range(1f, changeInterval + 1f);
//    }

//    // Sync rotation speed
//    public void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info)
//    {
//        if (stream.IsWriting) // MasterClient sends speed
//        {
//            stream.SendNext(currentSpeed);
//        }
//        else // Others receive
//        {
//            currentSpeed = (float)stream.ReceiveNext();
//        }
//    }
//}

using UnityEngine;

public class LogRotator : MonoBehaviour
{
    private float currentSpeed;
    private float targetSpeed;
    private float changeTimer;

    [SerializeField] private float minSpeed = 50f;
    [SerializeField] private float maxSpeed = 200f;
    [SerializeField] private float changeInterval = 1.5f;

    private void Start()
    {
        PickNewRotation();
    }

    private void Update()
    {
        transform.Rotate(0, 0, currentSpeed * Time.deltaTime);

        changeTimer -= Time.deltaTime;
        if (changeTimer <= 0f)
        {
            PickNewRotation();
        }

        currentSpeed = Mathf.Lerp(currentSpeed, targetSpeed, Time.deltaTime * 2f);
    }
    private void PickNewRotation()
    {
        float direction = Random.value > 0.5f ? 1f : -1f;
        float speed = Random.Range(minSpeed, maxSpeed);

        targetSpeed = direction * speed;
        changeTimer = Random.Range(1f, changeInterval + 1f);
    }
}
