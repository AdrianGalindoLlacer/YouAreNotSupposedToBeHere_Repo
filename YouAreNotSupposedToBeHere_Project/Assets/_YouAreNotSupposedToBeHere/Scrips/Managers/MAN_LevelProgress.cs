using UnityEngine;

public static class MAN_LevelProgress
{
    private const string SaveKey = "UnlockedLevel";
    public static int GetUnlockedLevel()
    {
        return PlayerPrefs.GetInt(SaveKey, 1); // Devuelve 1 si no hay valor guardado
    }
    public static void UnlockLevel(int level)
    {
        int currentLevel = GetUnlockedLevel();
        if (level > currentLevel)
        {
            PlayerPrefs.SetInt(SaveKey, level);
            PlayerPrefs.Save();
        }
    }

    public static void ResetProgress()
    {
        PlayerPrefs.DeleteKey(SaveKey);
        PlayerPrefs.Save();
    }
}
