using System;
using MicrogameCourse.Framework;
using UnityEngine;
using UnityEngine.UI;

namespace MicrogameCourse.Microgames
{
    public class MG3GameManager : MicrogameBehaviour
    {
        [Header("Game Variables")]
        [SerializeField] public Camera cam;
        [SerializeField] private GameObject targetPrefab;

        [Header("Timing Variables")]
        [SerializeField] private float maxSpawnTimerDuration;
        [SerializeField] private float maxPlayerStateChangeTimerDuration;
        [SerializeField] private float targetSpawnTimer;
        [SerializeField] public float playerStateChangeTimer;

        [Header("Object Pooling Variables")]
        [SerializeField] public Vector3 targetPoolLocation;
        [SerializeField] public int maxNumberOfTargets;
        

        public enum TypeState
        {
            Red,
            Green
        }

        public TypeState playerState;

        void Start()
        {
            targetPoolLocation = new Vector3(20, 20, 0);
            targetSpawnTimer = maxSpawnTimerDuration / 2;
            playerStateChangeTimer = maxPlayerStateChangeTimerDuration;

            SpawnTargetsIntoPool();
        }

        private void SpawnTargetsIntoPool()
        {
            for (int i = 0; i < maxNumberOfTargets; i++)
            {
                Instantiate(targetPrefab, targetPoolLocation, Quaternion.identity);
            }
        }

        public override void Begin(MicrogameSession session)
        {
            base.Begin(session);
            Session.leftPanelTextObject.text = $"TIME: {timer:0.00}";
            Session.rightPanelTextObject.text = $"SCORE: {localScore}";
            SetPlayerState();
        }

        void Update()
        {
            if (!IsRunning) return;

            timer -= Time.deltaTime;
            
            CyclePlayerState();
            Session.leftPanelTextObject.text = $"TIME: {timer:0.00}";

            if (timer <= 0)
            {
                if (localScore > 0)
                {
                    Session.winningText = $"You scored {localScore} points!";
                    Win();
                }
                else if (localScore <= 0)
                {
                    Session.losingText = $"You scored {localScore} points...";
                    Lose();
                }
            }
        }

        private void SetPlayerState()
        {
            playerState = UnityEngine.Random.Range(0, 2) == 0 ? TypeState.Red : TypeState.Green;
            SetBackgroundColor();
        }

        private void CyclePlayerState()
        {
            playerStateChangeTimer -= Time.deltaTime;

            if (playerStateChangeTimer <= 1)
            {
                if (playerState == TypeState.Red)
                {
                    ChangePlayerState(TypeState.Green);
                }
                else if (playerState == TypeState.Green)
                {
                    ChangePlayerState(TypeState.Red);
                }

                playerStateChangeTimer = maxPlayerStateChangeTimerDuration;
            }
        }

        private void SetBackgroundColor()
        {
            if (playerState == TypeState.Red) { cam.backgroundColor = new Color(255, 0, 0, 255); }
            else if (playerState == TypeState.Green) { cam.backgroundColor = new Color(0, 255, 0, 255); }
            else { cam.backgroundColor = new Color(0, 0, 0, 255); }
        }

        // private void TargetSpawnCycle(int amount)
        // {
        //     if (targetSpawnTimer > 0)
        //     {
        //         targetSpawnTimer -= Time.deltaTime;
        //     }
        //     else if (targetSpawnTimer <= 0)
        //     {
        //         for (int i = 1; i <= amount; i++)
        //         {
        //             SpawnTarget();
        //             // Spawn from pool
        //         }
        //         targetSpawnTimer = maxSpawnTimerDuration - UnityEngine.Random.Range(0f, maxSpawnTimerDuration);
        //     }
        // }

        private void ChangePlayerState(TypeState type)
        {
            playerState = type;
            SetBackgroundColor();
        }

        public void UpdateScore(bool hitCorrectTarget)
        {
            if (hitCorrectTarget)
            {
                localScore += 1;
                Session.rightPanelTextObject.text = $"SCORE: {localScore}";
            }
            else
            {
                localScore -= 1;
                Session.rightPanelTextObject.text = $"SCORE: {localScore}";
            }
        }
    }
}
