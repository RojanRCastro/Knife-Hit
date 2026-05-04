using UnityEngine;
using UnityEngine.UI;
using TMPro;
//using UnityEditor.Rendering;

public class PlayerProfileUI : MonoBehaviour
{
    public GameObject profilePanel;
    public TMP_InputField nameInput;
    public TextMeshProUGUI userIdText;
    public TextMeshProUGUI warningToFillPlayerName;
    public Image selectedAvatarPreview;
    public Sprite[] avatarOptions;
    public static Sprite[] AvatarOptions;
    public Button[] avatarBtn;
    public Button saveBtn;

    private Color normalColor = Color.white;
    private Color selectedColor = Color.yellow;

    private int selectedAvatarIndex = 0;

    private void Awake()
    {
        AvatarOptions = avatarOptions;
    }
    private void Start()
    {
        userIdText.text = $"User ID: {PlayerProfile.GetUserID()}";

        nameInput.characterLimit = 12;

        if (!PlayerProfile.IsProfileSet)
        {
            profilePanel.SetActive(true);

        }
        else
        {
            profilePanel.SetActive(false);
            //LoadSavedProfile();
            LoadProfileUI();
        }
        SetupAvatarButton();
        saveBtn.onClick.AddListener(SaveProfile);

        //Hiding placeholder in input field when selected
        nameInput.onSelect.AddListener(delegate { HidePlaceHolder(); });

        //Show placeholder when not selected
        nameInput.onDeselect.AddListener(delegate { ShowPlaceHolder(); });

    }

    void HidePlaceHolder()
    {
        if (nameInput.placeholder != null) 
            nameInput.placeholder.gameObject.SetActive(false);
    }

    void ShowPlaceHolder()
    {
        if (string.IsNullOrEmpty(nameInput.text) && nameInput.placeholder != null)
            nameInput.placeholder.gameObject.SetActive(true);
    }

    void SelectAvatar(int index)
    {
        selectedAvatarIndex = index;

    }

    //private void HighlightAvatar(int index)
    //{
    //    for (int i = 0; i < avatarOptions.Length; i++)
    //    {
    //        avatarOptions[i].color = (i == index) ? Color.yellow : Color.white;
    //    }
    //}

    void SetupAvatarButton()
    {
            for (int i = 0; i < avatarBtn.Length && i < avatarOptions.Length; i++)
            {
                int index = i;
                avatarBtn[i].onClick.AddListener(() => SelectedAvatar(index));
                avatarBtn[i].image.sprite = avatarOptions[i];
            }

        SelectAvatar(0);//default avatar
    }

    void SelectedAvatar(int index)
    {
        selectedAvatarIndex = index;
        if(selectedAvatarIndex >= 0 &&  selectedAvatarIndex < avatarOptions.Length)
            selectedAvatarPreview.sprite = avatarOptions[index];

        //Highlight selected, reset others
        for (int i = 0; i < avatarBtn.Length; i++)
            avatarBtn[i].image.color = (i == index) ? selectedColor : normalColor;

    }

    public void LoadProfileUI()
    {
        nameInput.text = PlayerProfile.GetName();
        int savedIndex = PlayerProfile.GetAvatarIndex();
        SelectedAvatar(savedIndex); // Also updates avatar preview + highlight
    }

    //public void LoadSavedProfile()
    //{
    //    nameInput.text = PlayerProfile.GetName();
    //    int avatarIndex = PlayerProfile.GetAvatarIndex();
    //    selectedAvatarIndex = avatarIndex;

    //    if (avatarIndex >= 0 && avatarIndex < avatarOptions.Length)
    //    {
    //        selectedAvatarPreview.sprite = avatarOptions[avatarIndex];

    //        for (int i = 0; i < avatarBtn.Length; i++)
    //            avatarBtn[i].image.color = (i == avatarIndex) ? selectedColor : normalColor;
    //    }

    //    if (userIdText != null)
    //    {
    //        userIdText.text = $"User ID: {PlayerProfile.GetUserID()}";
    //    }
    //}

    void SaveProfile()
    {
        string playerName = nameInput.text.Trim();
        if (string.IsNullOrEmpty(playerName))
        {
            if (warningToFillPlayerName != null)
            {
                warningToFillPlayerName.text = "Player name cannot be empty";
                warningToFillPlayerName.gameObject.SetActive(true);
            }
            return;
        }

        if (warningToFillPlayerName != null)
            warningToFillPlayerName.gameObject.SetActive(false);

        PlayerProfile.SetProfile(playerName, selectedAvatarIndex);
        FindAnyObjectByType<MainMenu>()?.UpdateProfileUI();
        profilePanel.SetActive(false);
    }
}
