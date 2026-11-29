using MicrogameCourse.Framework;
using MicrogameCourse.Microgames;
using Unity.VisualScripting;
using UnityEngine;

public class ShipController : MonoBehaviour
{
    
    [Header("Game Variables")]
    [SerializeField] public MG2GameManager gameManager;

    [Header("Player Variables")]
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private Transform nose;
    [SerializeField] private Transform back;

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
        SetRandomRotation();
        GetLaunchVector(); Debug.Log("Launch Vector: " + launchVector);
    }

    void Update()
    {
        if (!hasLaunched) return;

        FaceVelocity();
        RunTimeout();
    }

    private void SetRandomRotation()
    {
        transform.rotation = Quaternion.Euler(0, 0, UnityEngine.Random.Range(-20, 20));
    }

    private void GetLaunchVector()
    {
        launchVector = new Vector2(nose.position.x - back.position.x, nose.position.y - back.position.y).normalized;
    }

    public void LaunchShip()
    {
        rb.linearVelocity = launchVector * launchSpeed;
        hasLaunched = true;
    }

    private void RunTimeout()
    {
        _flightTimer -= Time.deltaTime;

        if (_flightTimer <= 0)
        {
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
            _flightTimer = flightTimer;
            gameManager.Win();
        }
    }

    void OnTriggerExit2D(Collider2D area)
    {
        if (area.name == "Area")
        {
            gameManager.Lose();
        }
    }
}
