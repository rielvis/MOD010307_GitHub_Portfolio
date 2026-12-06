using MicrogameCourse.Framework;
using MicrogameCourse.Microgames;
using UnityEngine;

public class ShipController : MonoBehaviour
{
    
    [Header("Game Variables")]
    [SerializeField] private MG2GameManager gameManager;
    [SerializeField] private MG2Session gameSession;

    [Header("Player Variables")]
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private Transform nose;
    [SerializeField] private Transform back;
    [SerializeField] private GameObject trajectoryLine;

    [Header("Launch Variables")]
    [SerializeField] private Vector2 launchVector;
    [SerializeField] private float launchSpeed;
    [SerializeField] public bool hasLaunched;
    [SerializeField] private float flightTimer;
    private float _flightTimer;
    
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        hasLaunched = false;
        _flightTimer = flightTimer;
    }

    void Start()
    {
        SetRandomTransform();
    }

    void Update()
    {
        if (!hasLaunched) return;
        if (!gameManager.IsRunning) return;

        gameSession.shipLinearVelocity = rb.linearVelocity;

        FaceVelocity();
        RunTimeout();
    }

    public void SetRandomTransform()
    {
        transform.position = new Vector3(Random.Range(-1, 1), -4, 0);
        transform.rotation = Quaternion.Euler(0, 0, Random.Range(-20, 20));
        GetLaunchVector();
    }

    private void GetLaunchVector()
    {
        launchVector = new Vector2(nose.position.x - back.position.x, nose.position.y - back.position.y).normalized;
    }

    public void LaunchShip()
    {
        if (hasLaunched) return;

        rb.linearVelocity = launchVector * launchSpeed;
        trajectoryLine.SetActive(false);
        hasLaunched = true;
    }

    private void RunTimeout()
    {
        _flightTimer -= Time.deltaTime;

        if (_flightTimer <= 0)
        {
            gameSession.losingText = $"The ship got stranded in orbit...\n\nYou helped the ship successfully {gameManager.localScore} times.";
            gameManager.playerHasLost = true;
            gameManager.Lose();
        }
    }

    private void FaceVelocity() // taken from W3:B3 tutorial
    {
        // Too slow to have a clear direction: keep the current rotation.
        if (rb.linearVelocity.sqrMagnitude < 0.01f) return;

        // Atan2 gives the angle of the velocity from the x axis. The sprite points up (90 degrees), so subtract 90.
        float angle = Mathf.Atan2(rb.linearVelocity.y, rb.linearVelocity.x) * Mathf.Rad2Deg - 90f;
        Quaternion wanted = Quaternion.Euler(0f, 0f, angle);
        transform.rotation = Quaternion.RotateTowards(transform.rotation, wanted, 540f * Time.deltaTime);
            // This rotates the whole game object, which is also where the rigidbody is
    }

    void OnTriggerEnter2D(Collider2D trigger)
    {
        if (trigger.name == "Destination")
        {
            gameManager.localScore += 1;
            gameSession.rightPanelText = $"SCORE: {gameManager.localScore}";

            _flightTimer = flightTimer;
            rb.linearVelocity = new Vector2(0, 0);
            hasLaunched = false;
            trajectoryLine.SetActive(true);
            gameManager.ResetObjects();
        }
    }

    void OnTriggerExit2D(Collider2D area)
    {
        if (area.name == "Area" && rb.linearVelocity != new Vector2(0, 0))
        {
            gameManager.playerHasLost = true;
            gameSession.losingText = $"The ship flew away and is now lost in space forever...\n\nYou helped the ship successfully {gameManager.localScore} times.";
            gameManager.Lose();
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Planet")
        {
            gameManager.playerHasLost = true;
            gameSession.losingText = $"The ship crashed into a planet...\n\nYou helped the ship successfully {gameManager.localScore} times.";
            gameManager.Lose();
        }
    }
}
