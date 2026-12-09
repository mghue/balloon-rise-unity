using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    [SerializeField] private BalloonController balloon;
    [SerializeField] private Slider airSlider;
    [SerializeField] private Text heightText;
    [SerializeField] private Text messageText;

    public static GameManager Instance { get; private set; }

    private float bestHeight;
    private bool gameEnded;

    public void Configure(BalloonController player, Slider airMeter, Text heightLabel, Text messageLabel)
    {
        balloon = player;
        airSlider = airMeter;
        heightText = heightLabel;
        messageText = messageLabel;
    }

    private void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;
    }

    private void Update()
    {
        if (balloon == null)
        {
            return;
        }

        bestHeight = Mathf.Max(bestHeight, balloon.transform.position.y);
        if (airSlider != null)
        {
            airSlider.value = balloon.Air01;
        }

        if (heightText != null)
        {
            heightText.text = $"Height {Mathf.Max(0, Mathf.RoundToInt(bestHeight))} m";
        }

        if (gameEnded && Input.GetKeyDown(KeyCode.R))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }

    public void EndGame(string reason)
    {
        gameEnded = true;
        if (messageText != null)
        {
            messageText.text = $"{reason}\nHeight: {Mathf.Max(0, Mathf.RoundToInt(bestHeight))} m\nPress R to restart";
            messageText.enabled = true;
        }
    }
}
