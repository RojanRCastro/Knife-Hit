using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.UI;
using System;
using Photon.Pun;
using System.Collections;

public class MainMenu : MonoBehaviour
{
    public GameObject profilePanel;
    public Image avatarDisplay;
    public TMP_Text displayName;


    private void Start()
    {
        UpdateProfileUI();
    }

    public void SinglePlayer()
    {
        SceneManager.LoadScene("SinglePlayer");
    }

    public void MultiPlayer()
    {
        StartCoroutine(CleanStartMatchmaking());
    }

    private IEnumerator CleanStartMatchmaking()
    {
        if (PhotonNetwork.IsConnected)
        {
            PhotonNetwork.Disconnect();
            while (PhotonNetwork.IsConnected)
            {
                yield return null;
            }
        }

        SceneManager.LoadScene("MatchMakingScene");
    }

    public void OpenProfilePanel()
    {
            profilePanel.SetActive(true);
            FindAnyObjectByType<PlayerProfileUI>()?.LoadProfileUI();
    }
    public void UpdateProfileUI()
    {
        if (PlayerProfileUI.AvatarOptions != null && PlayerProfile.GetAvatarIndex() < PlayerProfileUI.AvatarOptions.Length)
        avatarDisplay.sprite = PlayerProfileUI.AvatarOptions[PlayerProfile.GetAvatarIndex()];
                
        displayName.text = PlayerProfile.GetName();
    }


}
