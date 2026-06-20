using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("UI")]
    public Text instructionText;
    public Text streakText;
    public Text timerText;

    [Header("Timing")]
    public float reactionWindow = 1.0f;

    private int currentStreak = 0;
    private float currentTimer = 0f;
    private bool isWaitingForInput = false;
    private string currentCorrectKey = "";

    void Awake() => Instance = this;

    void Start()
    {
        GenerateNewChallenge();
    }

    void Update()
    {
        if (!isWaitingForInput) return;

        currentTimer -= Time.deltaTime;
        timerText.text = currentTimer.ToString("F2");

        if (currentTimer <= 0f)
        {
            MissChallenge();
        }

        if (Input.anyKeyDown)
        {
            string pressed = GetPressedKey();
            if (pressed == currentCorrectKey)
            {
                HitChallenge();
            }
            else if (!string.IsNullOrEmpty(pressed))
            {
                WrongKey();
            }
        }
    }

    string GetPressedKey()
    {
        if (Input.GetKeyDown(KeyCode.UpArrow)) return "Up";
        if (Input.GetKeyDown(KeyCode.DownArrow)) return "Down";
        if (Input.GetKeyDown(KeyCode.LeftArrow)) return "Left";
        if (Input.GetKeyDown(KeyCode.RightArrow)) return "Right";
        if (Input.GetKeyDown(KeyCode.Space)) return "Space";
        return "";
    }

    public void GenerateNewChallenge()
    {
        string[] keys = { "Up", "Down", "Left", "Right", "Space" };
        currentCorrectKey = keys[Random.Range(0, keys.Length)];
        
        instructionText.text = $"Press <color=#FFD700>{currentCorrectKey}</color>";
        instructionText.color = Color.white;
        timerText.text = reactionWindow.ToString("F2");
        
        currentTimer = reactionWindow;
        isWaitingForInput = true;
    }

    void HitChallenge()
    {
        isWaitingForInput = false;
        currentStreak++;
        streakText.text = $"🔥 Streak: {currentStreak}";
        instructionText.text = "✅ NAILED IT!";
        instructionText.color = Color.green;
        Invoke(nameof(GenerateNewChallenge), 0.3f);
    }

    void WrongKey()
    {
        isWaitingForInput = false;
        instructionText.text = "❌ WRONG KEY!";
        instructionText.color = Color.red;
        ResetStreak();
        Invoke(nameof(GenerateNewChallenge), 0.8f);
    }

    void MissChallenge()
    {
        isWaitingForInput = false;
        instructionText.text = "⏰ TOO SLOW!";
        instructionText.color = Color.gray;
        ResetStreak();
        Invoke(nameof(GenerateNewChallenge), 0.8f);
    }

    void ResetStreak()
    {
        currentStreak = 0;
        streakText.text = $"Streak: {currentStreak}";
    }
}