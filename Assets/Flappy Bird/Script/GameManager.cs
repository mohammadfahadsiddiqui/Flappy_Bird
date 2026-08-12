using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Start Screen")]
    [SerializeField] private GameObject logo;
    [SerializeField] private GameObject playButton;

    [Header("Score")]
    [SerializeField] private TMP_Text score;

    [Header("Game Ready")]
    [SerializeField] private GameObject gameReadyPanel;

    [Header("Game Over")]
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private TMP_Text gameOverScore;
    [SerializeField] private TMP_Text gameOverBestScore;

    [Header("References")]
    [SerializeField] private PlayerController playerController;
    [SerializeField] private PipeSpawner pipeSpawner;

    public GameState GameState { get; private set; }

    private int currentScore;
    private int bestScore;
    private Camera mainCamera;
    [SerializeField] private float shakeDuration = 0.2f;
    [SerializeField] private float shakeAmount = 0.2f;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        mainCamera = Camera.main;

        bestScore = PlayerPrefs.GetInt("BestScore", 0);

        currentScore = 0;

        score.text = "0";
        gameOverScore.text = "0";
        gameOverBestScore.text = bestScore.ToString();

        ChangeState(GameState.Home);
    }

    public void ChangeState(GameState newState)
    {
        GameState = newState;

        switch (GameState)
        {
            case GameState.Home:

                Time.timeScale = 0f;

                logo.SetActive(true);
                playButton.SetActive(true);

                gameReadyPanel.SetActive(false);
                gameOverPanel.SetActive(false);

                break;

            case GameState.GetReady:

                Time.timeScale = 0f;

                logo.SetActive(false);
                playButton.SetActive(false);

                gameReadyPanel.SetActive(true);
                gameOverPanel.SetActive(false);

                break;

            case GameState.Playing:

                Time.timeScale = 1f;

                logo.SetActive(false);
                playButton.SetActive(false);

                gameReadyPanel.SetActive(false);
                gameOverPanel.SetActive(false);

                break;

            case GameState.GameOver:

                Time.timeScale = 0f;

                gameOverPanel.SetActive(true);

                gameOverScore.text = currentScore.ToString();
                gameOverBestScore.text = bestScore.ToString();

                break;
        }
    }

    public void PlayButton()
    {
        ChangeState(GameState.GetReady);
    }

    public void StartGame()
    {
        currentScore = 0;
        score.text = "0";

        ChangeState(GameState.Playing);
    }

    public void AddScore()
    {
        if (GameState != GameState.Playing)
            return;

        currentScore++;
        score.text = currentScore.ToString();

        AudioManager.Instance.Score();
    }

    public void GameOver()
    {
        GameState = GameState.GameOver;
        StartCoroutine(ShakeCamera());
        score.gameObject.SetActive(false);
        gameOverPanel.SetActive(true);
        playButton.SetActive(true);


        gameOverScore.text = currentScore.ToString();
        
        if (currentScore > bestScore)
        {
            bestScore = currentScore;
        }
        gameOverBestScore.text = bestScore.ToString();
}
        IEnumerator ShakeCamera()
    {
        Vector3 originalPos = mainCamera.transform.position;
        float timer = 0f;

        while(timer < shakeDuration)
        {
            timer += Time.deltaTime;
            float x = Random.Range(-shakeAmount, shakeAmount);
            float y = Random.Range(-shakeAmount, shakeAmount);

            mainCamera.transform.position = originalPos + new Vector3(x, y, 0f);

            yield return null;
        }
        mainCamera.transform.position = originalPos;
    }

public void ResetGame()
{
    Debug.Log("Restart Pressed");

    Time.timeScale = 1f;
    SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
}

    public int GetScore()
    {
        return currentScore;
    }

    public int GetBestScore()
    {
        return bestScore;
    }
}