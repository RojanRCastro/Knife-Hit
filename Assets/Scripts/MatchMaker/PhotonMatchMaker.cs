using UnityEngine;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine.SceneManagement;
using System;

public class PhotonMatchMaker : MonoBehaviourPunCallbacks
{
    private void Start()
    {
        // Ensure player name is set
        string playerName = PlayerProfile.GetName();
        if (string.IsNullOrEmpty(playerName))
        {
            Debug.LogWarning("Player name is not set. Profile must be completed before matchmaking.");
            return;
        }

        // Set Photon nickname
        PhotonNetwork.NickName = playerName;

        // Set custom avatar index as Photon player property
        ExitGames.Client.Photon.Hashtable customProps = new ExitGames.Client.Photon.Hashtable();
        customProps["AvatarIndex"] = PlayerProfile.GetAvatarIndex();
        PhotonNetwork.LocalPlayer.SetCustomProperties(customProps);

        //PhotonNetwork.ConnectToRegion("asia");
        
        if (!PhotonNetwork.IsConnected)
        {
            PhotonNetwork.ConnectUsingSettings();
        }
        else
        {
            //Already conected, go straight to matchmaking
            PhotonNetwork.JoinRandomRoom();
        }
        
    }

    public override void OnConnectedToMaster()
    {
        Debug.Log("Connected to Photon Master Server" + PhotonNetwork.NickName);
        PhotonNetwork.JoinRandomRoom();//trying to join existing server

    }

    public override void OnJoinRandomFailed(short returnCode, string message)
    {
        Debug.Log("JoinRandomRoom failed: " + message + " — Creating a new room...");
        RoomOptions roomOptions = new RoomOptions { MaxPlayers = 2 };
        PhotonNetwork.CreateRoom(null, roomOptions);
    }

    public override void OnJoinedRoom()
    {
        Debug.Log("Joined Room : " + PhotonNetwork.CurrentRoom.Name);
        Debug.Log("Current Player count : " + PhotonNetwork.CurrentRoom.PlayerCount);
        //if (PhotonNetwork.CurrentRoom.PlayerCount == 2)
        //{
        //    Debug.Log("Room is full. Starting game...");
        //    StartGame();
        //}
        //else
        //{
        //    Debug.Log("waiting for Player...");
        //}
    }

    public override void OnPlayerEnteredRoom(Player newPlayer)
    {
        Debug.Log("New Player Joined: " + newPlayer.NickName);
        Debug.Log("Player Count: " + PhotonNetwork.CurrentRoom.PlayerCount);

        //if (PhotonNetwork.CurrentRoom.PlayerCount == 2)
        //{
        //    Debug.Log("Room full after new player. Starting game...");
        //    StartGame();
        //}
    }

    //private void StartGame()
    //{
    //    PhotonNetwork.LoadLevel("OnlineMP");
    //}

    public override void OnDisconnected(DisconnectCause cause)
    {
        Debug.LogWarning("Disconnected from Photon: " + cause.ToString());
    }

    public void LeaveMatchmaking()
    {
        if (PhotonNetwork.IsConnected)
        {
            if (PhotonNetwork.InRoom)
            {
                PhotonNetwork.LeaveRoom();
            }
            PhotonNetwork.Disconnect();
        }
    }
}
