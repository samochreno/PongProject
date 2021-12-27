using UnityEngine;

namespace samochreno
{
    public class ReturnToPool : MonoBehaviour
    {
        [Header("Objects pool name")]
        [SerializeField] private string nameInPool;

        [Header("If enabled ObjectPooler.Return() will trigger on OnEnable() with the delay below")]
        [SerializeField] private bool triggerOnEnable;

        [Header("If enabled ObjectPooler.Return() will trigger on Start() with the delay below")]
        [SerializeField] private bool triggerOnStart;

        [Header("Delay in seconds")]
        [SerializeField] private float delay;

        private void Start()
        {
            if (triggerOnStart)
                Return();
        }

        private void OnEnable()
        {
            if (triggerOnEnable)
                Return();
        }

        private void Return() => Invoke(nameof(FinalReturn), delay);

        private void FinalReturn() => ObjectPooler.Return(nameInPool, gameObject);
    }
}
