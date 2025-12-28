using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class GameManager : MonoBehaviour
{
    [Header("Portraits & Names")]
    public Image playerImage;
    public Image cpuImage;
    public TMP_Text playerNameText;
    public TMP_Text cpuNameText;

    [Header("Round & Info")]
    public TMP_Text roundText;
    public Button HomeButton;
    public Button undo1Button;
    public Button undo2Button;
    public Button undo3Button;

    [Header("HP (Hearts)")]
    public Transform playerHearts;
    public Transform cpuHearts;
    public GameObject heartPrefab;
    public Button healButton;

    [Header("Attack Buttons")]
    public Button btnS;
    public Button btnM;
    public Button btnSw;

    [Header("Attack Icons & Messages")]
    public Image playerAttackIcon;
    public Image cpuAttackIcon;
    public TMP_Text centerMessageText;
    public Sprite iconS;
    public Sprite iconM;
    public Sprite iconSw;

    [System.Serializable]
    class Wrapper { public List<Character> characters; }

    private List<Character> roster = new();
    private Character playerChar, cpuChar;

    private Stack<int> pHP = new();
    private Stack<int> cHP = new();
    private Queue<string> pQ = new();
    private Queue<string> cQ = new();

    private int round = 1;
    private const int MAX_HP = 3;
    private bool hasHealed = false;
    private bool undoUsed = false;
    private Stack<UndoRound> undoStack = new Stack<UndoRound>();


    void Awake()
    {
        var ta = Resources.Load<TextAsset>("characters");
        if (ta == null) return;

        var data = JsonUtility.FromJson<Wrapper>(ta.text);
        if (data == null || data.characters == null) return;

        roster = data.characters;

        playerChar = roster.Find(c => c.name == SelectedData.PlayerName) ?? roster[0];
        cpuChar = roster.Find(c => c.name == SelectedData.CpuName) ?? roster[(roster.Count > 1) ? Random.Range(0, roster.Count) : 0];

        ApplyPortraits();
        ApplyNames();
        ResetMatch();

        btnS.onClick.AddListener(() => OnAttack("S"));
        btnM.onClick.AddListener(() => OnAttack("M"));
        btnSw.onClick.AddListener(() => OnAttack("Sw"));

        if (DifficultyManager.Instance.current == Difficulty.Easy)
        {
            healButton.gameObject.SetActive(false);

            undo1Button.gameObject.SetActive(true);
            undo2Button.gameObject.SetActive(true);
            undo3Button.gameObject.SetActive(true);

            undo1Button.onClick.AddListener(() => UndoSteps(1));
            undo2Button.onClick.AddListener(() => UndoSteps(2));
            undo3Button.onClick.AddListener(() => UndoSteps(3));
        }

        if (DifficultyManager.Instance.current == Difficulty.Normal)
        {
            healButton.gameObject.SetActive(true);

            undo1Button.gameObject.SetActive(false);
            undo2Button.gameObject.SetActive(false);
            undo3Button.gameObject.SetActive(false);
            healButton.onClick.AddListener(HealPlayer);
        }
        if (DifficultyManager.Instance.current == Difficulty.Hard)
        {
            healButton.gameObject.SetActive(false);

            undo1Button.gameObject.SetActive(false);
            undo2Button.gameObject.SetActive(false);
            undo3Button.gameObject.SetActive(false);
        }
    }


    void ApplyPortraits()
    {
        playerImage.rectTransform.localScale = new Vector3(1, 1, 1);
        cpuImage.rectTransform.localScale = new Vector3(-1, 1, 1);

        playerImage.sprite = Resources.Load<Sprite>($"Sprites/{playerChar.sprite}");
        cpuImage.sprite = Resources.Load<Sprite>($"Sprites/{cpuChar.sprite}");
        playerImage.enabled = playerImage.sprite != null;
        cpuImage.enabled = cpuImage.sprite != null;
    }

    void ApplyNames()
    {
        playerNameText.text = playerChar.name;
        cpuNameText.text = cpuChar.name;
    }

    void ResetMatch()
    {
        pHP.Clear();
        cHP.Clear();
        pQ.Clear();
        cQ.Clear();

        for (int i = 0; i < MAX_HP; i++)
        {
            pHP.Push(1);
            cHP.Push(1);
        }

        round = 1;
        RenderHearts();
        UpdateRoundUI();

        centerMessageText.gameObject.SetActive(false);
        playerAttackIcon.enabled = false;
        cpuAttackIcon.enabled = false;
    }

    void RenderHearts()
    {
        foreach (Transform t in playerHearts) Destroy(t.gameObject);
        foreach (Transform t in cpuHearts) Destroy(t.gameObject);

        for (int i = 0; i < pHP.Count; i++) Instantiate(heartPrefab, playerHearts);
        for (int i = 0; i < cHP.Count; i++) Instantiate(heartPrefab, cpuHearts);
    }

    void UpdateRoundUI()
    {
        roundText.text = $"Round {round}";
    }

    public void OnAttack(string playerAtk)
    {
        if (pHP.Count == 0 || cHP.Count == 0) return;
        SaveUndo();
        StartCoroutine(ResolveRound(playerAtk));
    }

    IEnumerator ResolveRound(string playerAtk)
    {
        SetButtonsInteractable(false);
        string cpuAtk = PickCpuAttack();

        yield return StartCoroutine(ShowAttacks(playerAtk, cpuAtk));

        int res = Rps(playerAtk, cpuAtk);

        bool playerLost = false;
        bool cpuLost = false;

        if (res > 0)
        {
            StartCoroutine(FadeOut(cpuAttackIcon));
            if (cHP.Count > 0) cHP.Pop();
            RenderHearts();
            cpuLost = true;
        }
        else if (res < 0)
        {
            StartCoroutine(FadeOut(playerAttackIcon));
            if (pHP.Count > 0) pHP.Pop();
            RenderHearts();
            playerLost = true;
        }

        if (!playerLost) Push3(pQ, playerAtk);
        else pQ.Clear();

        if (!cpuLost) Push3(cQ, cpuAtk);
        else cQ.Clear();

        Combo pc, cc;
        bool pCombo = TryCombo(pQ, playerChar, out pc);
        bool cCombo = TryCombo(cQ, cpuChar, out cc);

        if (pCombo && pc.bonusDamage > 0)
        {
            int dealt = DealDamage(cHP, pc.bonusDamage);
            yield return StartCoroutine(Flash(cpuImage));
            RenderHearts();
            yield return StartCoroutine(ShowComboMessage($"{playerChar.name} atliko {pc.name}! (-{dealt})"));
            pQ.Clear();
        }

        if (cCombo && cc.bonusDamage > 0)
        {
            int dealt = DealDamage(pHP, cc.bonusDamage);
            yield return StartCoroutine(Flash(playerImage));
            RenderHearts();
            yield return StartCoroutine(ShowComboMessage($"{cpuChar.name} atliko {cc.name}! (-{dealt})"));
            cQ.Clear();
        }

        if (pHP.Count == 0 || cHP.Count == 0)
        {
            yield return new WaitForSeconds(0.5f);

            centerMessageText.gameObject.SetActive(true);
            centerMessageText.text = pHP.Count == 0 ? "CPU Wins!" : "Player Wins!";
            HomeButton.gameObject.SetActive(true);

            FightRecord record = new FightRecord();
            record.playerName = playerChar.name;
            record.cpuName = cpuChar.name;
            record.winner = (pHP.Count == 0) ? cpuChar.name : playerChar.name;

            FightHistoryManager.Instance?.SaveFight(record);

            yield break;
        }

        yield return new WaitForSeconds(2f);
        playerAttackIcon.enabled = false;
        cpuAttackIcon.enabled = false;

        round++;
        UpdateRoundUI();
        yield return StartCoroutine(RoundIntro());
        SetButtonsInteractable(true);
    }

    IEnumerator ShowComboMessage(string msg)
    {
        centerMessageText.gameObject.SetActive(true);
        centerMessageText.text = msg;

        yield return new WaitForSeconds(2f);

        centerMessageText.text = "";
        centerMessageText.gameObject.SetActive(false);
    }

    IEnumerator ShowAttacks(string pAtk, string cAtk)
    {
        playerAttackIcon.sprite = GetIcon(pAtk);
        cpuAttackIcon.sprite = GetIcon(cAtk);
        playerAttackIcon.enabled = true;
        cpuAttackIcon.enabled = true;
        yield return new WaitForSeconds(2f);
    }

    Sprite GetIcon(string atk)
    {
        return atk switch
        {
            "S" => iconS,
            "M" => iconM,
            "Sw" => iconSw,
            _ => null
        };
    }

    IEnumerator FadeOut(Image img)
    {
        if (!img) yield break;
        var c = img.color;

        for (float t = 0; t < 1; t += Time.deltaTime)
        {
            c.a = 1f - t;
            img.color = c;
            yield return null;
        }
        img.enabled = false;
        img.color = new Color(c.r, c.g, c.b, 1f);
    }

    IEnumerator Flash(Image img)
    {
        if (!img) yield break;
        var origColor = img.color;
        var origScale = img.transform.localScale;

        img.color = Color.white;
        img.transform.localScale = origScale * 1.05f;
        yield return new WaitForSeconds(0.15f);

        img.transform.localScale = origScale;
        img.color = origColor;
    }

    IEnumerator RoundIntro()
    {
        centerMessageText.gameObject.SetActive(true);
        centerMessageText.text = $"ROUND {round}";
        yield return new WaitForSeconds(1.5f);
        centerMessageText.gameObject.SetActive(false);
    }

    void SetButtonsInteractable(bool on)
    {
        btnS.interactable = on;
        btnM.interactable = on;
        btnSw.interactable = on;
    }

    string PickCpuAttack()
    {
        string[] atk = { "S", "M", "Sw" };
        return atk[Random.Range(0, atk.Length)];
    }

    int Rps(string a, string b)
    {
        if (a == b) return 0;
        if ((a == "S" && b == "Sw") ||
            (a == "Sw" && b == "M") ||
            (a == "M" && b == "S"))
            return +1;
        return -1;
    }

    void Push3(Queue<string> q, string atk)
    {
        q.Enqueue(atk);
        if (q.Count > 3) q.Dequeue();
    }

    bool TryCombo(Queue<string> q, Character who, out Combo hit)
    {
        hit = null;
        if (q.Count < 3) return false;

        var arr = q.ToArray();
        var a = arr[^3];
        var b = arr[^2];
        var c = arr[^1];

        foreach (var cb in who.combos)
        {
            if (cb.pattern[0] == a && cb.pattern[1] == b && cb.pattern[2] == c)
            {
                hit = cb;
                return true;
            }
        }
        return false;
    }

    int DealDamage(Stack<int> hp, int dmg)
    {
        int taken = 0;
        while (dmg-- > 0 && hp.Count > 0)
        {
            hp.Pop();
            taken++;
        }
        return taken;
    }

    public void HealPlayer()
    {
        if (hasHealed) return;
        if (pHP.Count >= MAX_HP) return;

        pHP.Push(1);
        RenderHearts();
        hasHealed = true;

        healButton.interactable = false;

        centerMessageText.gameObject.SetActive(true);
        centerMessageText.text = "You healed +1 HP!";
    }



    void SaveUndo()
    {
        UndoRound u = new UndoRound();
        u.pHP = pHP.Count;
        u.cHP = cHP.Count;
        u.pQ = new List<string>(pQ);
        u.cQ = new List<string>(cQ);
        u.round = round;

        undoStack.Push(u);
    }


    public void UndoSteps(int steps)
    {
        if (undoUsed) return;
        undoUsed = true;

        undo1Button.interactable = false;
        undo2Button.interactable = false;
        undo3Button.interactable = false;

        if (undoStack.Count == 0) return;

        if (steps > undoStack.Count)
            steps = undoStack.Count;

        UndoRound u = null;

        for (int i = 0; i < steps; i++)
        {
            u = undoStack.Pop();
        }

        pHP.Clear();
        cHP.Clear();
        for (int i = 0; i < u.pHP; i++) pHP.Push(1);
        for (int i = 0; i < u.cHP; i++) cHP.Push(1);
        RenderHearts();

        pQ = new Queue<string>(u.pQ);
        cQ = new Queue<string>(u.cQ);

        round = u.round;
        UpdateRoundUI();

        centerMessageText.gameObject.SetActive(true);
        centerMessageText.text = $"UNDO -{steps}";
    }





    public void Home()
    {
        SceneManager.LoadScene("MainMenu");
    }
}