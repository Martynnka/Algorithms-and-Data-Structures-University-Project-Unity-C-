using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class CharacterSelect : MonoBehaviour
{
    [Header("UI")]
    public TMP_Text title;
    public Button studentasBtn;
    public Button destytojasBtn;
    public Button darbuotojasBtn;
    public Button playButton;

    [System.Serializable] class Wrapper { public List<Character> characters; }

    private List<Character> roster = new List<Character>();
    private string picked = null;

    void Start()
    {
        var ta = Resources.Load<TextAsset>("characters");
        if (ta != null)
        {
            var wrap = JsonUtility.FromJson<Wrapper>(ta.text);
            if (wrap != null && wrap.characters != null)
            {
                roster = wrap.characters;
            }
        }

        studentasBtn?.onClick.RemoveAllListeners();
        destytojasBtn?.onClick.RemoveAllListeners();
        darbuotojasBtn?.onClick.RemoveAllListeners();

        studentasBtn?.onClick.AddListener(() => Pick("Studentas"));
        destytojasBtn?.onClick.AddListener(() => Pick("Dėstytojas"));
        darbuotojasBtn?.onClick.AddListener(() => Pick("Darbuotojas"));

        if (playButton) playButton.gameObject.SetActive(false);

        SelectedData.PlayerName = null;
        SelectedData.CpuName = null;
    }


    void Pick(string name)
    {
        picked = name;

        if (title != null) title.text = $"SELECTED: {name}";

        var pool = roster.FindAll(c => c.name != name);
        var cpu = (pool.Count > 0) ? pool[Random.Range(0, pool.Count)].name : name;

        SelectedData.PlayerName = name;
        SelectedData.CpuName = cpu;

        if (playButton) playButton.gameObject.SetActive(true);

    }

    public void OnPlay()
    {

        SceneManager.LoadScene("SampleScene");
    }
    public void Onexit()
    {
        SceneManager.LoadScene("MainMenu");
    }
}