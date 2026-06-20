using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public Text instructionText;
    public Text streakText;
    public Text timerText;

    void Start()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.instructionText = instructionText;
            GameManager.Instance.streakText = streakText;
            GameManager.Instance.timerText = timerText;
        }
    }
}