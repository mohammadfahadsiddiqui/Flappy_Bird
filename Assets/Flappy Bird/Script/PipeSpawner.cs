using System.Collections.Generic;
using UnityEngine;

public class PipeSpawner : MonoBehaviour
{
    [Header("Pipe Settings")]
    [SerializeField] private PipeController pipePrefab;
    [SerializeField] private float spawnRate = 2f;
    [SerializeField] private float heightOffset = 0.8f;
    [SerializeField] private int poolSize = 10;

    private Queue<PipeController> pipePool = new Queue<PipeController>();
    private List<PipeController> allPipes = new List<PipeController>();

    private float timer;
    private Camera mainCamera;

    private void Awake()
    {
        mainCamera = Camera.main;

        CreatePool();
    }
    private void SetSpawnPosition()

    {
        float screenRight = mainCamera.orthographicSize * mainCamera.aspect;

float spawnX = screenRight + 0.5f;
Vector3 pos = transform.position;
pos.x = spawnX;

transform.position = pos;}
    

    private void Update()
    {
        if (GameManager.Instance == null)
            return;

        if (GameManager.Instance.GameState != GameState.Playing)
            return;

        timer += Time.deltaTime;

        if (timer >= spawnRate)
        {
            SpawnPipe();
            timer = 0f;
        }
    }

    private void CreatePool()
    {
        for (int i = 0; i < poolSize; i++)
        {
            PipeController pipe = Instantiate(pipePrefab, transform);

            pipe.Initialize(this);
            pipe.gameObject.SetActive(false);

            pipePool.Enqueue(pipe);
        }
    }

    private void SpawnPipe()
    {
        PipeController pipe;

        if (pipePool.Count > 0)
        {
            pipe = pipePool.Dequeue();
        }
        else
        {
            pipe = Instantiate(pipePrefab, transform);
            pipe.Initialize(this);
        }

        float spawnX = mainCamera.ViewportToWorldPoint(new Vector3(1, 0, 0)).x + 2f;
        float randomY = Random.Range(-heightOffset, heightOffset);

        pipe.transform.position = new Vector3(spawnX, randomY, 0f);
        pipe.transform.rotation = Quaternion.identity;
        pipe.gameObject.SetActive(true);
    }

    public void ReturnToPool(PipeController pipe)
    {
        pipe.gameObject.SetActive(false);
        pipePool.Enqueue(pipe);
    }

    public void ResetSpawner()
{
    foreach (PipeController pipe in FindObjectsByType<PipeController>(FindObjectsSortMode.None))
    {
        Destroy(pipe.gameObject);
    }

    timer = 0f;

    CreatePool();
}
}