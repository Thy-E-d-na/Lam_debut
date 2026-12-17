using UnityEngine;

public static class TutorialState
{
    public static bool IsOpen;

    public static bool HasSeen(string id) => PlayerPrefs.GetInt("Tut_" + id, 0) == 1;

    public static void MarkSeen(string id)
    {
        PlayerPrefs.SetInt("Tut_" + id, 1);
        PlayerPrefs.Save();
    }

    public static void ResetSeen(string id) => PlayerPrefs.DeleteKey("Tut_" + id);
}
