using MicrogameCourse.Framework;
using UnityEngine;

namespace MicrogameCourse.Microgames
{
    public class MG3Session : MicrogameSession
    {
        public override void Finish(bool won)
        {
            base.Finish(won);

            Camera.main.backgroundColor = primaryGameColor;
        }
    }
}

