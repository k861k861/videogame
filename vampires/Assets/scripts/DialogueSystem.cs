using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class DialogueSystem : MonoBehaviour
{
    [Header("UI References")]
    public GameObject dialogueBox;
    public TextMeshProUGUI speakerText;
    public TextMeshProUGUI dialogueText;
    public GameObject healthBar;
    public GameObject vampireLabel;

    [Header("Hint UI")]
    public TextMeshProUGUI hintText;

    [Header("References")]
    public HeroController hero;
    public VampireController vampire;

    private string[][] allDialogues = new string[][]
    {
        new string[] {
            "Hero|Hello? Is anyone in here?",
            "Hero|I have come to end your reign of terror!",
            "Vampire|...",
            "Vampire|Another fool stumbles into my castle.",
            "Hero|I am no fool. I have trained my whole life.",
            "Vampire|How adorable. They all say that.",
            "Hero|Enough talk. Face me!",
            "Vampire|So be it. Die like all the others.",
        },
        new string[] {
            "Hero|I told you I would return.",
            "Vampire|Im p-possible...",
            "Vampire|You should be dead.",
            "Hero|I was. It did not stick.",
            "Vampire|What ARE you?",
            "Hero|Someone who will not give up.",
            "Vampire|Then I will just have to try harder.",
        },
        new string[] {
            "Hero|Back again.",
            "Vampire|How are you still alive...",
            "Hero|Every time I die I learn something new.",
            "Vampire|That is... not supposed to happen.",
            "Hero|Get used to it.",
            "Vampire|Nothing has ever come back like you.",
        },
        new string[] {
            "Hero|...",
            "Vampire|You have nothing to say anymore?",
            "Hero|Nothing. Let us just fight.",
            "Vampire|I find myself almost looking forward.",
            "Hero|Do not get sentimental.",
            "Vampire|Too late for that I think.",
        },
        new string[] {
            "Hero|Again.",
            "Vampire|Again.",
        },
    };

    private int currentLine = 0;
    private string[] currentDialogue;
    public bool dialogueActive = false;

    void Start()
    {
        dialogueBox.SetActive(false);

        if (healthBar != null)
            healthBar.SetActive(false);
        if (vampireLabel != null)
            vampireLabel.SetActive(false);

        // Hide hint box and text completely
        if (hintText != null)
        {
            hintText.gameObject.SetActive(false);
            hintText.transform.parent
                .gameObject.SetActive(false);
        }

        if (hero != null)
            hero.enabled = false;
        if (vampire != null)
            vampire.canMove = false;

        Invoke("StartIntro", 1f);
    }

    void Update()
    {
        if (!dialogueActive) return;

        if (Keyboard.current.spaceKey.wasPressedThisFrame)
            NextLine();
    }

    void StartIntro()
    {
        if (hero != null)
            hero.enabled = true;

        InvokeRepeating("CheckHeroArrived", 0.5f, 0.5f);
    }

    void CheckHeroArrived()
    {
        if (hero != null && hero.hasArrived)
        {
            CancelInvoke("CheckHeroArrived");
            StartDialogue();
        }
    }

    void StartDialogue()
    {
        int run = hero != null ? hero.runNumber : 0;
        if (run >= allDialogues.Length)
            run = allDialogues.Length - 1;

        currentDialogue = allDialogues[run];
        currentLine = 0;
        dialogueActive = true;
        dialogueBox.SetActive(true);
        ShowLine(currentLine);
    }

    void ShowLine(int index)
    {
        string[] parts = currentDialogue[index].Split('|');
        speakerText.text = parts[0];
        dialogueText.text = parts[1];
    }

    void NextLine()
    {
        currentLine++;

        if (currentLine >= currentDialogue.Length)
        {
            EndDialogue();
            return;
        }

        ShowLine(currentLine);
    }

    void EndDialogue()
    {
        dialogueActive = false;
        dialogueBox.SetActive(false);

        if (healthBar != null)
            healthBar.SetActive(true);
        if (vampireLabel != null)
            vampireLabel.SetActive(true);

        if (vampire != null)
            vampire.ShowHealthBar();

        if (hero != null)
            hero.canFight = true;
        if (vampire != null)
            vampire.canMove = true;

        if (hero != null && hero.runNumber == 0)
            ShowHint("Press I to attack!");

        Debug.Log("Fight begins!");
    }

    public void StartNewRound()
    {
        if (healthBar != null)
            healthBar.SetActive(false);
        if (vampireLabel != null)
            vampireLabel.SetActive(false);

        HideHint();

        InvokeRepeating("CheckHeroArrived", 0.5f, 0.5f);
    }

    public void ShowHint(string message)
    {
        if (hintText != null)
        {
            // Activate both parent and text
            hintText.transform.parent
                .gameObject.SetActive(true);
            hintText.gameObject.SetActive(true);
            hintText.text = message;
            Debug.Log("Hint shown: " + message);
        }
        else
        {
            Debug.LogError(
                "HintText is NULL! " +
                "Drag HintText into DialogueSystem!");
        }
    }

    public void HideHint()
    {
        if (hintText != null)
        {
            hintText.transform.parent
                .gameObject.SetActive(false);
            hintText.gameObject.SetActive(false);
            hintText.text = "";
        }
    }
}