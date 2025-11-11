using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [Header("UI References")]
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI gameOverText;
    [SerializeField] private TextMeshProUGUI finalScoreText;
    [SerializeField] private TextMeshProUGUI startText;
    [SerializeField] private GameObject gameOverPanel;

    void Awake()
    {
        // Singleton pattern
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        // Initialize UI
        if (scoreText != null)
        {
            scoreText.text = "0";
        }

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }

        if (startText != null)
        {
            startText.gameObject.SetActive(true);
        }
    }

    public void UpdateScore(int score)
    {
        if (scoreText != null)
        {
            scoreText.text = score.ToString();
        }

        // Hide start text when game starts
        if (startText != null && startText.gameObject.activeSelf)
        {
            startText.gameObject.SetActive(false);
        }
    }

    public void ShowGameOverScreen(int finalScore)
    {
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }

        if (finalScoreText != null)
        {
            finalScoreText.text = "Score: " + finalScore.ToString();
        }

        if (gameOverText != null)
        {
            gameOverText.gameObject.SetActive(true);
        }
    }

    public void HideGameOverScreen()
    {
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }

        if (gameOverText != null)
        {
            gameOverText.gameObject.SetActive(false);
        }
    }

    public void ShowStartText()
    {
        if (startText != null)
        {
            startText.gameObject.SetActive(true);
        }
    }

    public void HideStartText()
    {
        if (startText != null)
        {
            startText.gameObject.SetActive(false);
        }
    }
}