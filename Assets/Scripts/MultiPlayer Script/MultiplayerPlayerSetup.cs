//using Photon.Pun;
//using Photon.Realtime;
//using UnityEngine;
//using ExitGames.Client.Photon;

//public class MultiplayerPlayerSetup : MonoBehaviour
//{
//    public PlayerInfoUI playerInfoUI;

//    void Start()
//    {
//        if (photonView.IsMine)
//        {
//            // Set custom properties for avatar and name
//            ExitGames.Client.Photon.Hashtable props = new ExitGames.Client.Photon.Hashtable
//            {
//                { "PlayerName", PlayerProfile.GetName() },
//                { "AvatarIndex", PlayerProfile.GetAvatarIndex() }
//            };
//            PhotonNetwork.LocalPlayer.SetCustomProperties(props);
//        }

//        SetupUI();
//    }

//    void SetupUI()
//    {
//        if (photonView.IsMine)
//        {
//            playerInfoUI.SetInfo(
//                PlayerProfileUI.AvatarOptions[PlayerProfile.GetAvatarIndex()],
//                PlayerProfile.GetName()
//            );
//        }
//        else
//        {
//            string name = photonView.Owner.NickName;
//            int avatarIndex = 0;

//            if (photonView.Owner.CustomProperties.ContainsKey("AvatarIndex"))
//                avatarIndex = (int)photonView.Owner.CustomProperties["AvatarIndex"];

//            if (photonView.Owner.CustomProperties.ContainsKey("PlayerName"))
//                name = photonView.Owner.CustomProperties["PlayerName"].ToString();

//            playerInfoUI.SetInfo(PlayerProfileUI.AvatarOptions[avatarIndex], name);
//        }
//    }
//}

using Photon.Pun;
using Photon.Realtime;
using UnityEngine;
using ExitGames.Client.Photon;

public class MultiplayerPlayerSetup : MonoBehaviourPun
{
    private PlayerInfoUI playerInfoUI;

    private const string PlayerNameKey = "PlayerName";
    private const string AvatarIndexKey = "AvatarIndex";

    void Start()
    {
        if (photonView.IsMine)
        {
            // Set custom properties for avatar and name
            var props = new Hashtable
            {
                { PlayerNameKey, PlayerProfile.GetName() },
                { AvatarIndexKey, PlayerProfile.GetAvatarIndex() }
            };
            PhotonNetwork.LocalPlayer.SetCustomProperties(props);
        }

        AssignPlayerInfoUI();
        SetupUI();
    }

    void AssignPlayerInfoUI()
    {
        if (photonView.IsMine)
        {
            // Local player gets the bottom UI
            playerInfoUI = GameObject.Find("PlayerInfoPanel")?.GetComponent<PlayerInfoUI>();
        }
        else
        {
            // Opponent gets the top UI
            playerInfoUI = GameObject.Find("OpponentInfoPanel")?.GetComponent<PlayerInfoUI>();
        }
    }

    void SetupUI()
    {
        if (playerInfoUI == null)
            return;

        if (photonView.IsMine)
        {
            playerInfoUI.SetInfo(
                PlayerProfileUI.AvatarOptions[PlayerProfile.GetAvatarIndex()],
                PlayerProfile.GetName()
            );
        }
        else
        {
            var owner = photonView.Owner;
            var props = owner.CustomProperties;

            string name = owner.NickName;
            int avatarIndex = 0;

            if (props.TryGetValue(AvatarIndexKey, out var avatarObj) && avatarObj is int idx)
                avatarIndex = idx;

            if (props.TryGetValue(PlayerNameKey, out var nameObj) && nameObj is string playerName)
                name = playerName;

            playerInfoUI.SetInfo(PlayerProfileUI.AvatarOptions[avatarIndex], name);
        }
    }
}