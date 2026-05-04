using UnityEngine;
using Photon.Pun;
using Photon.Realtime;

public class MultiplayerGameManager : MonoBehaviourPunCallbacks
{
    public GameObject logObject;
    [SerializeField] private PlayerInfoUI playerInfoUI;
    [SerializeField] private PlayerInfoUI opponentInfoUI;
    [SerializeField] private string playerPrefabName = "MultiplayerPlayer"; // Ensure this matches the prefab in Resources


    private void Start()
    {
        if (!PhotonNetwork.IsConnected)
        {
            Debug.LogError("Not connected to Photon. Cannot spawn player.");
            return;
        }

        Vector3 spawnPos = PhotonNetwork.IsMasterClient
            ? new Vector3(0, -3.5f, 0)   // Bottom player
            : new Vector3(0, 3.5f, 0);   // Top player

        Quaternion rotation = PhotonNetwork.IsMasterClient
            ? Quaternion.identity
            : Quaternion.Euler(0, 0, 180); // Rotate top player for correct visual

        GameObject player = PhotonNetwork.Instantiate(playerPrefabName, spawnPos, rotation);
        player.GetComponent<MultiplayerKnifeThrow>().isTopPlayer = !PhotonNetwork.IsMasterClient;

        // Flip the log for the second player (non-master)
        if (!PhotonNetwork.IsMasterClient && logObject != null)
        {
            logObject.transform.rotation = Quaternion.Euler(0, 0, 180);
        }

        // Set self UI
        int avatarIndex = (int)PhotonNetwork.LocalPlayer.CustomProperties["AvatarIndex"];
        string playerName = PhotonNetwork.LocalPlayer.NickName;
        Sprite avatar = PlayerProfileUI.AvatarOptions[avatarIndex];

        playerInfoUI.SetInfo(avatar, playerName);  // Bottom
    }

    public override void OnPlayerEnteredRoom(Player newPlayer)
    {
        if (newPlayer.IsLocal) return; // Avoid showing self as opponent

        int avatarIndex = (int)newPlayer.CustomProperties["AvatarIndex"];
        string name = newPlayer.NickName;
        Sprite avatar = PlayerProfileUI.AvatarOptions[avatarIndex];

        opponentInfoUI.SetInfo(avatar, name);  // Top
    }
}
