using UnityEngine;
using UnityEngine.Events;

namespace samochreno
{
    /// <summary>
    /// Class that checks for tag on OnTriggerEnter2D, OnTriggerStay2D, OnTriggerExit2D and invokes UnityEvents connected to the OnTrigger2D in the inspector.
    /// </summary>
    public class OnTrigger2D : MonoBehaviour
    {
        [SerializeField] private string tagString;
        [SerializeField] private UnityEvent onTriggerEnter;
        [SerializeField] private UnityEvent onTriggerStay;
        [SerializeField] private UnityEvent onTriggerExit;

        private void OnTriggerEnter2D(Collider2D t_other)
        {
            if (t_other.gameObject.CompareTag(tagString))
            {
                if (onTriggerEnter != null)
                    onTriggerEnter.Invoke();
            }
        }

        private void OnTriggerStay2D(Collider2D t_other)
        {
            if (t_other.gameObject.CompareTag(tagString))
            {
                if (onTriggerStay != null)
                    onTriggerStay.Invoke();
            }
        }

        private void OnTriggerExit2D(Collider2D t_other)
        {
            if (t_other.gameObject.CompareTag(tagString))
            {
                if (onTriggerExit != null)
                    onTriggerExit.Invoke();
            }
        }
    }
}
