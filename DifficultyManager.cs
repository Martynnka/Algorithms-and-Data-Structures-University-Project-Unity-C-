using UnityEngine;

public enum Difficulty { Easy = 0, Normal = 1, Hard = 2 }

public class DifficultyManager : MonoBehaviour
{
    public static DifficultyManager Instance;

    public Difficulty current;

    private const string DIFF_KEY = "GAME_DIFFICULTY";

    void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        current = (Difficulty)PlayerPrefs.GetInt(DIFF_KEY, 0);
    }

    public void SetDifficulty(Difficulty d)
    {
        current = d;
        PlayerPrefs.SetInt(DIFF_KEY, (int)d);
        PlayerPrefs.Save();
    }
}
