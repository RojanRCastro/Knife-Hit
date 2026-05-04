using UnityEngine;

public static class PlayerProfile
{
    private const string PlayerNameKey = "PlayerName";
    private const string AvatarIndexKey = "AvatarIndex";
    private const string UserIdKey = "UserId";

    //Get the saved player Name or default
    public static string PlayerName => PlayerPrefs.GetString(PlayerNameKey, "Player");

    //Get the saved avatar index or 0 if not set
    public static int AvatarIndex => PlayerPrefs.GetInt(AvatarIndexKey, 0);

    //Get permanent unique user id
    public static string UserId => PlayerPrefs.GetString(UserIdKey, "");

    //check if player profile has been set
    public static bool IsProfileSet => PlayerPrefs.HasKey(PlayerNameKey) && PlayerPrefs.HasKey(UserIdKey);

    //set name and avatar (creat userid if not yet created)
    public static void SetProfile (string name, int avatarIndex)
    {
        //if no userid exist, generate and store one 
        if (!PlayerPrefs.HasKey(UserIdKey))
        {
            string newUserId = System.Guid.NewGuid().ToString();// unique permanent userid created
            PlayerPrefs.SetString(UserIdKey, newUserId);
        }

        PlayerPrefs.SetString(PlayerNameKey, name);
        PlayerPrefs.SetInt(AvatarIndexKey, avatarIndex);

        PlayerPrefs.Save();// save immediately to disk
    }

    public static string GetName() => PlayerPrefs.GetString(PlayerNameKey, "Player");
    public static int GetAvatarIndex() => PlayerPrefs.GetInt(AvatarIndexKey, 0);
    public static string GetUserID() => PlayerPrefs.GetString(UserIdKey);
    //for debugging
    public static void ResetProfile()
    {
        PlayerPrefs.DeleteKey(PlayerNameKey);
        PlayerPrefs.DeleteKey(AvatarIndexKey);
        PlayerPrefs.DeleteKey(UserIdKey);
    } 
}
