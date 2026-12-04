using System.Threading;
using UnityEngine;

// There will be multiple "Hunter" objects that spawn in this scene. They are target areas that off-screen hunters are aiming at.
// They should spawn at a random location within the play area. Shortly after, they should trigger a "shot".
// If the player is caught in their area, the player dies and the game is over.

namespace MicrogameCourse.Microgames
{
    public class HunterController : MonoBehaviour
    {
        [Header("Player Variables")]
        private bool isPlayerSeen = false;

        [Header("Hunter Variables")]
        [SerializeField] private SpriteRenderer sr;

        [Header("Timer")]
        [SerializeField, Min(3)] private float shotTime;
        private float shotTimer;

        [Header("Other")]
        [SerializeField] private float sizeLimit;

        public MG1GameManager gameManager;
        private GameObject player;

        void Start()
        {
            gameManager = GameObject.Find("GameManager").GetComponent<MG1GameManager>();
            sr = GetComponent<SpriteRenderer>();

            // Begin a countdown to the "shot".
            shotTime = gameManager.hunterShotTime;
            SetTimer(shotTime);

            // Set a random position within the play area.
            SetRandomSize(1, 3);
        }

        void Update()
        {
            RunTimer();
            ChangeColor();
        }

        private void SetRandomSize(float minSize, float maxSize)
        {
            float scaleV = Random.Range(minSize, maxSize);

            transform.localScale = new Vector3(scaleV, scaleV, scaleV);
        }

        private void SetTimer(float time)
        {
            shotTimer = time;
        }

        private void RunTimer()
        {
            if (shotTimer > 0)
            {
                shotTimer -= Time.deltaTime;
            }
            else if (shotTimer <= 0)
            {
                Shoot();
            }
        }

        private void ChangeColor()
        {
            if (shotTimer > (shotTime * (2 / 3)))
            {
                sr.color = new Color(255, 255, 0, 127);
            }
            else if (shotTimer > (shotTime * (1 / 3)))
            {
                sr.color = new Color(255, 127, 0, 127);
            }
            else if (shotTimer < (shotTime * (1 / 3)))
            {
                sr.color = new Color(255, 0, 0, 127);
            }
        }

        private void Shoot()
        {
            if (isPlayerSeen)
            {
                gameManager.isPlayerHit = true;
                Destroy(gameObject);
            }
            else if (!isPlayerSeen)
            {
                gameManager.isPlayerHit = false;
                Destroy(gameObject);
                gameManager.localScore += 1;
            }

        }

        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.gameObject.name == "Player")
            {
                player = collision.gameObject;
                isPlayerSeen = true;
            }
        }

        private void OnTriggerExit2D(Collider2D collision)
        {
            if (collision.gameObject.name == "Player" && gameManager.isPlayerHit == false)
            {
                isPlayerSeen = false;
            }
        }
    }
}

