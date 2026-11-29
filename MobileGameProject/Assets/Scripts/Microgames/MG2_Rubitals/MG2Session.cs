using MicrogameCourse.Framework;
using UnityEngine;

namespace MicrogameCourse.Microgames
{
    public class MG2Session : MicrogameSession
    {
        [SerializeField] private Vector2 shipLinearVelocity;

        public override void ResumeGame()
        {
            base.ResumeGame();

            player.GetComponent<Rigidbody2D>().linearVelocity = shipLinearVelocity;
        }
    }
}

