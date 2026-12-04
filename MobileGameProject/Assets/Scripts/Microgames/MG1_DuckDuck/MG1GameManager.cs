using System.Threading;
using MicrogameCourse.Framework;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;
using UnityEngine.UI;

namespace MicrogameCourse.Microgames
{
    public class MG1GameManager : MicrogameBehaviour
    {
        /// <summary>
        /// Game states, hunter spawning, waves/rounds measured as "hunter ammo"
        /// where the round beings when they "reload" and finishes when they run out of ammo.
        /// </summary>
        
        [Header("Player Variables")]
        [SerializeField] public bool isPlayerHit;

        [Header("Hunter Variables")]
        [SerializeField] public GameObject hunterPrefab;
        [SerializeField] private float hunterSpawnDelay;
        [SerializeField] public float hunterShotTime;
        [SerializeField] private float hunterSpawnTimer;
        

        void Update()
        {
            if (!IsRunning) return;

            timer = TickDown(timer, Time.deltaTime);
            Session.leftPanelTextObject.text = $"TIMER: {timer:0.00}";
            Session.rightPanelTextObject.text = $"SCORE: {localScore}";

            HunterSpawnCycle();

            if (timer <= 0 && !isPlayerHit)
            {
                Win();
            }
            else if (isPlayerHit)
            {
                Lose();
            }
        }

        public static float TickDown(float timer, float deltaTime)
        {
            return timer -= deltaTime;
        }

        private void HunterSpawnCycle()
        {
            hunterSpawnTimer -= Time.deltaTime;

            if (hunterSpawnTimer <= 0)
            {
                Instantiate(hunterPrefab, new Vector3(Random.Range(-2, 2), Random.Range(-2, 2), 0), Quaternion.identity);
                hunterSpawnTimer = hunterSpawnDelay;
            }
        }
    }
}

