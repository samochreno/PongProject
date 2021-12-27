using UnityEngine;

namespace samochreno
{
    public class LockToObject : MonoBehaviour
    {
        [Header("Object to lock to")]
        [SerializeField] private Transform objectToLockTo;

        [Header("Axies to lock")]
        [SerializeField] private bool x;
        [SerializeField] private bool y;

        [Header("Update types")]
        [SerializeField] private bool update;
        [SerializeField] private bool fixedUpdate;
        [SerializeField] private bool lateUpdate;

        private void Update()
        {
            if (update)
                Lock();
        }

        private void FixedUpdate()
        {
            if (fixedUpdate)
                Lock();
        }

        private void LateUpdate()
        {
            if (lateUpdate)
                Lock();
        }

        private void Lock()
        {
            if (x && !y)
                transform.position = new Vector2(objectToLockTo.position.x, transform.position.y);
            else if (!x && y)
                transform.position = new Vector2(transform.position.x, objectToLockTo.position.y);
            else if (x && y)
                transform.position = new Vector2(objectToLockTo.position.x, objectToLockTo.position.y);
            else
                throw new System.Exception("No lock axies have been specified in the inspector.");
        }
    }
}
