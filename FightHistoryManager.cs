using System.Collections.Generic;
using System.IO;
using UnityEngine;
using TMPro;

public class FightHistoryManager : MonoBehaviour
{
    public static FightHistoryManager Instance;

    private string filePath;

    private LinkedList<FightRecord> fightHistory = new LinkedList<FightRecord>();

    private TMP_Text historyTextUI;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        filePath = Path.Combine(Application.persistentDataPath, "fight_history.json");

        LoadHistory();
    }

    public void SaveFight(FightRecord record)
    {
        fightHistory.AddLast(record);   
        SaveHistory();                    
    }

    public void SaveHistory()
    {
        List<FightRecord> listVersion = new List<FightRecord>(fightHistory);

        FightHistoryData wrapper = new FightHistoryData();
        wrapper.fights = listVersion;

        string json = JsonUtility.ToJson(wrapper, true);
        File.WriteAllText(filePath, json);
    }

    public void LoadHistory()
    {
        if (File.Exists(filePath))
        {
            string json = File.ReadAllText(filePath);
            FightHistoryData wrapper = JsonUtility.FromJson<FightHistoryData>(json);

            fightHistory = new LinkedList<FightRecord>(wrapper.fights);
        }
        else
        {
            fightHistory = new LinkedList<FightRecord>();
        }
    }

    public void ShowHistory()
    {
        if (historyTextUI == null)
            historyTextUI = GameObject.Find("History text")?.GetComponent<TMP_Text>();

        LoadHistory(); 

        if (fightHistory.Count == 0)
        {
            historyTextUI.text = "Total 0 fights";
            return;
        }

        System.Text.StringBuilder sb = new System.Text.StringBuilder();
        sb.AppendLine($"Total ({fightHistory.Count} fights):\n");

        foreach (var fight in fightHistory)
        {
            sb.AppendLine($"{fight.playerName} vs {fight.cpuName}");
            sb.AppendLine($"Winner: {fight.winner}");
            sb.AppendLine("-----------------------------");
        }

        historyTextUI.text = sb.ToString();
    }
}


[System.Serializable]
public class FightRecord
{
    public string playerName;
    public string cpuName;
    public string winner;
    public List<RoundLog> rounds = new List<RoundLog>();
}

[System.Serializable]
public class FightHistoryData
{
    public List<FightRecord> fights = new List<FightRecord>();
}
