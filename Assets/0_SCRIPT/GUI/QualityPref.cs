using UnityEngine;

public static class QualityPref
{
    private const string Key = "QualityLevel";

    // Runs once when the game starts, before the first scene loads
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void ApplySaved()
    {
        if (PlayerPrefs.HasKey(Key)) Apply(PlayerPrefs.GetInt(Key));
    }

    public static void Set(int level)
    {
        Apply(level);
        PlayerPrefs.SetInt(Key, level);
        PlayerPrefs.Save();
    }

    private static void Apply(int level)
    {
        level = Mathf.Clamp(level, 0, QualitySettings.names.Length - 1);
        QualitySettings.SetQualityLevel(level, true);
    }
}