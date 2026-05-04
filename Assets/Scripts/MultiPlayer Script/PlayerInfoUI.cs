using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerInfoUI : MonoBehaviour
{
    public Image avatarImage;
    public TMP_Text nameText;

    public void SetInfo(Sprite avatarSprite, string playerName)
    {
        if (avatarImage != null) avatarImage.sprite = avatarSprite;
        if (nameText != null) nameText.text = playerName;
    }
}
