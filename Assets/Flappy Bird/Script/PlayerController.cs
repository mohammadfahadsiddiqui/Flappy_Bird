using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [Header("Floating")]
    [SerializeField] private float floatAmplitude = 0.1f;
    [SerializeField] private float floatSpeed = 4f;

    [Header("Movement")]
    [SerializeField] private float jumpForce = 4.59f;
    [SerializeField] private float rotationSpeed = 20f;

    private Rigidbody2D rb;
    private Vector3 startPosition;

    private bool gameStarted = false;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        startPosition = transform.position;

        rb.gravityScale = 0f;
        rb.linearVelocity = Vector2.zero;
    }

    private void Update()
    
    {

        if (Keyboard.current.rKey.wasPressedThisFrame)
    {
        GameManager.Instance.ResetGame();
    }

    // Your existing Update code..
        if (!gameStarted)
        {
            float y = startPosition.y +
                      Mathf.Sin(Time.time * floatSpeed) * floatAmplitude;

            transform.position = new Vector3(
                startPosition.x,
                y,
                startPosition.z);
        }

        if (gameStarted)
        {
            float angle = Mathf.Clamp(rb.linearVelocity.y * rotationSpeed, -90f, 30f);

            transform.rotation = Quaternion.Lerp(
                transform.rotation,
                Quaternion.Euler(0, 0, angle),
                Time.deltaTime * 10f);
        }
    }

    public void OnTap(InputAction.CallbackContext context)
    {
        if (!context.performed)
            return;

        switch (GameManager.Instance.GameState)
        {
            case GameState.Home:
                GameManager.Instance.PlayButton();
                break;

            case GameState.GetReady:

                gameStarted = true;

                rb.gravityScale = 1f;

                GameManager.Instance.StartGame();

                Flap();

                break;

            case GameState.Playing:

                Flap();

                break;
        }
        AudioManager.Instance.Fly();

    }

    private void Flap()
    {
        rb.linearVelocity = Vector2.zero;
        rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        GameManager.Instance.GameOver();

        AudioManager.Instance.Hit();
        StartCoroutine(DieSoundDelay());
    }

    IEnumerator DieSoundDelay()
    {
        yield return new WaitForSeconds(0.3f);
        AudioManager.Instance.Die();
    }

    public void ResetPlayer()
    {
        gameStarted = false;

        rb.gravityScale = 0f;
        rb.linearVelocity = Vector2.zero;

        transform.position = startPosition;
        transform.rotation = Quaternion.identity;
    }
    
}
