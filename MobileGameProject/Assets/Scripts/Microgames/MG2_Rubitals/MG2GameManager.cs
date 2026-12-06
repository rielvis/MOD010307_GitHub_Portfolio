using MicrogameCourse.Framework;
using UnityEngine;

namespace MicrogameCourse.Microgames
{
    public class MG2GameManager : MicrogameBehaviour
    {
        [Header("Player Variables")]
        [SerializeField] private ShipController ship;
        [SerializeField] public bool playerHasLost;
        
        [Header("Planet & Gravity Variables")]
        [SerializeField] private PlanetController planet1;
        [SerializeField] private PlanetController planet2;
        [SerializeField] private GameObject destination;
        [SerializeField] public float planetGravityStrength;

        void Start()
        {
            playerHasLost = false;
        }
        
        void Update()
        {
            if (!IsRunning) return;

            timer -= Time.deltaTime;
            Session.leftPanelTextObject.text = $"TIMER: {timer:0.00}";
            Session.rightPanelTextObject.text = $"SCORE: {localScore}";
            
            if (timer <= 0 && localScore > 0)
            {
                Session.winningText = $"The ship stayed on course!\n\nYou helped the ship reach its destination {localScore} times!";
                Win();
            }
            else if (timer <= 0 && localScore <= 0)
            {
                Session.losingText = $"So you really just sat there and didn't play...\n\nYou did not help the ship at all.";
                Lose();
            }
        }

        public void ResetObjects()
        {
            ship.SetRandomTransform();
            planet1.SetRandomTransform();
            planet2.SetRandomTransform();
            destination.transform.position = new Vector2(Random.Range(-1f, 1f), 2.8f);
        }
    }
}

