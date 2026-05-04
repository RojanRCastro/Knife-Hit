using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;
using Photon.Pun;
using Photon.Realtime;
using System.Collections;
using UnityEngine.SceneManagement;

public class MatchMakingUIManager : MonoBehaviourPunCallbacks
{
    [Header("Player UI")]
    public Image playerAvatarImage;
    public TMP_Text playerNameText;

    [Header("Opponent UI")]
    public Image opponentAvatarImage;
    public TMP_Text opponentNameText;
    public GameObject opponentPreview;

    [Header("Scrolling dummy avatar")]
    public ScrollRect dummyScroll;
    public float scrollSpeed = 100f;

    [Header("VS UI")]
    public GameObject vsImage;

    [Header("Waiting Text")]
    public TMP_Text waitingText;

    [Header("Timing")]
    public float revealDelay = 1f;
    public float vsDelay = 1.5f;
    public float startGameDelay = 2f;
    public float timeOut = 15f;

    private bool opponentFound = false;
    private Coroutine scrollRoutine;

    private void Start()
    {
        //Player UI from saved profile
        playerAvatarImage.sprite = PlayerProfileUI.AvatarOptions[PlayerProfile.GetAvatarIndex()];
        playerNameText.text = PlayerProfile.GetName();

        opponentPreview.SetActive(false);
        opponentNameText.text = "Searching...";
        vsImage.SetActive(false);

        scrollRoutine = StartCoroutine(ScrollDummyOpponents());

        StartCoroutine(TimeoutMatchmaking());
    }

    IEnumerator ScrollDummyOpponents()
    {
        yield return null; // Let UI layout update first

        RectTransform content = dummyScroll.content;

        // Duplicate content for seamless loop
        int originalCount = content.childCount;
        for (int i = 0; i < originalCount; i++)
        {
            GameObject clone = Instantiate(content.GetChild(i).gameObject, content);
        }

        float contentWidth = content.rect.width / 2f; // only the original half
        //Vector2 startPos = content.anchoredPosition;

        while (true)
        {
            content.anchoredPosition += Vector2.left * scrollSpeed * Time.deltaTime;

            if (Mathf.Abs(content.anchoredPosition.x) >= contentWidth)
            {
                content.anchoredPosition += Vector2.right * contentWidth;
            }

            yield return null;
        }
    }

    public override void OnJoinedRoom()
    {
        Debug.Log("Joined Room - Checking for opponent...");

        // If 2 players are already in the room (you are the 2nd one joining)
        if (PhotonNetwork.CurrentRoom.PlayerCount == 2 && !opponentFound)
        {
            Player opponent = null;
            foreach (var p in PhotonNetwork.PlayerList)
            {
                if (!p.IsLocal)
                {
                    opponent = p;
                    break;
                }
            }

            if (opponent != null)
            {
                opponentFound = true;
                StopCoroutine(scrollRoutine);
                StartCoroutine(ShowOpponent(opponent));
            }
        }
    }
    public override void OnPlayerEnteredRoom(Player newPlayer)
    {
        if (PhotonNetwork.CurrentRoom.PlayerCount == 2 && !opponentFound)
        {
            opponentFound = true;
            StopCoroutine(scrollRoutine);

            StartCoroutine(ShowOpponent(newPlayer));
        }
    }

    IEnumerator ShowOpponent(Player opponent)
    {
        waitingText.text = "Opponent Found";
        //yield return new WaitForSeconds(revealDelay);

        // STEP 1 — Replace last dummy avatar with actual opponent avatar
        RectTransform content = dummyScroll.content;
        int halfCount = content.childCount / 2;

        Transform lastDummy = content.GetChild(halfCount - 1);
        Image lastDummyImage = lastDummy.GetComponent<Image>();

        int avatarIndex = opponent.CustomProperties.ContainsKey("AvatarIndex")
            ? (int)opponent.CustomProperties["AvatarIndex"]
            : 0;

        lastDummyImage.sprite = PlayerProfileUI.AvatarOptions[avatarIndex];
        lastDummyImage.color = Color.white;

        // STEP 2 — Wait a little to let the scroll finish bringing that avatar into view
        yield return new WaitForSeconds(0.5f); // adjust timing as needed

        // STEP 3 — Stop scroll and hide dummy scroll
        DOTween.Kill(dummyScroll.content);
        dummyScroll.gameObject.SetActive(false);

        // STEP 4 — Animate real opponent avatar sliding in
        opponentPreview.SetActive(true);
        opponentNameText.text = opponent.NickName;
        opponentAvatarImage.sprite = PlayerProfileUI.AvatarOptions[avatarIndex];

        RectTransform opponentRect = opponentPreview.GetComponent<RectTransform>();
        Vector2 startPos = opponentRect.anchoredPosition;
        opponentRect.anchoredPosition = new Vector2(startPos.x + 500f, startPos.y); // slide from right
        opponentRect.DOAnchorPos(startPos, 0.5f).SetEase(Ease.OutQuart);

        yield return new WaitForSeconds(vsDelay);

        // STEP 5 — VS pop
        vsImage.SetActive(true);
        vsImage.transform.localScale = Vector3.zero;
        vsImage.transform.DOScale(2, 0.5f).SetEase(Ease.OutBack);

        yield return new WaitForSeconds(startGameDelay);
        PhotonNetwork.LoadLevel("OnlineMP");

    }

    IEnumerator TimeoutMatchmaking()
    {
        yield return new WaitForSeconds(timeOut);

        if (!opponentFound)
        {
            waitingText.text = "No Players found. Please try again";
            dummyScroll.gameObject.SetActive(false);
            yield return new WaitForSeconds(2f);

            if (PhotonNetwork.InRoom)
            {
                PhotonNetwork.LeaveRoom();
                while (PhotonNetwork.InRoom)
                {
                    yield return null;
                }
            }

            if (PhotonNetwork.IsConnected)
            {
                PhotonNetwork.Disconnect();
                while (PhotonNetwork.IsConnected)
                {
                    yield return null;
                }
            }
            SceneManager.LoadScene("MainMenu");

        }
    }
}
