using UnityEngine;

public class PipeController : MonoBehaviour
{
    [Header("Pipe Settings")]
    [SerializeField] private float moveSpeed = 1f;
    [SerializeField] private float hideXPosition = -10f;

    private PipeSpawner spawner;
    private ScoreZone scoreZone;

    void Awake()
    {
        scoreZone = GetComponentInChildren<ScoreZone>();
    }

    void OnEnable()
    {
        if (scoreZone != null)
        {
            scoreZone.ResetScoreZone();
        }
    }

    public void Initialize(PipeSpawner pipeSpawner)
    {
        spawner = pipeSpawner;
    }

    private void Update()
    {
        if (GameManager.Instance == null)
            return;

        if (GameManager.Instance.GameState != GameState.Playing)
            return;

        transform.Translate(Vector3.left * moveSpeed * Time.deltaTime);

        if (transform.position.x <= hideXPosition)
        {
            if (spawner != null)
            {
                spawner.ReturnToPool(this);
            }
        }
    }
}