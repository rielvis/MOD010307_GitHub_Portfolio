using UnityEngine;

namespace MicrogameCourse.Framework
{
    public abstract class MicrogameBehaviour : MonoBehaviour
    {
        // Microgame session
        [Header("MicrogameBehaviour Variables")]
        public bool IsRunning;
        public float timer;
        public int localScore; // per each Microgame instance
        protected MicrogameSession Session {get; private set;}

        void Start()
        {
            IsRunning = false;
        }

        public virtual void Begin(MicrogameSession session)
        {
            Session = session;
            IsRunning = true;
            timer = 20f;
        }

        public virtual void End()
        {
            IsRunning = false;
        }

        protected void Win()
        {
            if (IsRunning == true) Session.Finish(true);
        }

        protected void Lose()
        {
            if (IsRunning == true) Session.Finish(false);
        }
    }
}

