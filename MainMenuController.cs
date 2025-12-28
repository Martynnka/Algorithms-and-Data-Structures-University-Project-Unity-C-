using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
public class MainMenuController : MonoBehaviour
{
    [SerializeField] GameObject settingsPanel;
    [SerializeField] GameObject CombosPanel;
    [SerializeField] TMP_Text toggleMusicButtonText;
    [SerializeField] GameObject CreditsPanel;
    public GameObject logsPanel;
    private FightHistoryManager historyManager;
    public TMP_Text difficultyText;



    public void Play()
    {
        SceneManager.LoadScene("CharacterSelect");
    }

    public void OpenSettings()
    {
        settingsPanel.SetActive(true);
    }

    public void CloseSettings()
    {
        settingsPanel.SetActive(false);
    }

    public void QuitGame()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    public void ToggleMusic()
    {
        if (MusicManager.Instance != null)
        {
            MusicManager.Instance.ToggleMusic();
            UpdateMusicButtonText();
        }
    }

    void Start()
    {
        historyManager = FightHistoryManager.Instance;

        UpdateMusicButtonText();
        UpdateDifficultyText();

    }


    void UpdateMusicButtonText()
    {
        if (MusicManager.Instance.IsMuted())
        {
            toggleMusicButtonText.text = " ";
        }
        else
        {
            toggleMusicButtonText.text = "X";
        }
    }

    public void OpenCombos()
    {
        settingsPanel.SetActive(false);
        CombosPanel.SetActive(true);
    }
    public void CloseCombos()
    {
        CombosPanel.SetActive(false);
    }

    public void OpenCredits()
    {
        settingsPanel.SetActive(false);
        CreditsPanel.SetActive(true);
    }
    public void CloseCredits()
    { 
        CreditsPanel.SetActive(false);
    }

    public void OpenLogs()
    {
        logsPanel.SetActive(true);
        FightHistoryManager.Instance.ShowHistory();
    }

    public void CloseLogs()
    {
        logsPanel.SetActive(false);
    }

    public void SetEasy()
    {
        DifficultyManager.Instance.SetDifficulty(Difficulty.Easy);
        UpdateDifficultyText();
    }

    public void SetNormal()
    {
        DifficultyManager.Instance.SetDifficulty(Difficulty.Normal);
        UpdateDifficultyText();
    }

    public void SetHard()
    {
        DifficultyManager.Instance.SetDifficulty(Difficulty.Hard);
        UpdateDifficultyText();
    }


    void UpdateDifficultyText()
    {
        if (DifficultyManager.Instance.current == Difficulty.Easy)
        {
            difficultyText.text = "Difficulty: Easy";
        }
        if (DifficultyManager.Instance.current == Difficulty.Normal)
        {
            difficultyText.text = "Difficulty: Normal";
        }
        if (DifficultyManager.Instance.current == Difficulty.Hard)
        {
            difficultyText.text = "Difficulty: Hard";
        }

    }

}
