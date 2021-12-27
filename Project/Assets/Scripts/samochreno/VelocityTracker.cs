using UnityEngine;

namespace samochreno
{
    public class VelocityTracker : MonoBehaviour
    {
        [Header("If FixedUpdate is not selected, Update will be used.")]
        [SerializeField] private bool fixedUpdate;
        public Vector3 velocity { get; private set; }
        public Vector3 lastPos;

        private void Update()
        {
            if(!fixedUpdate) 
                UpdateVelocity(false);
        }

        private void FixedUpdate()
        {
            if(fixedUpdate) 
                UpdateVelocity(true);
        }

        private void UpdateVelocity(bool t_isFixed)
        {
            var currentPos = transform.position;
            var time = t_isFixed ? Time.fixedDeltaTime : Time.deltaTime;
            velocity = (currentPos - lastPos) / time;
            lastPos = currentPos;
        }
    }
}
