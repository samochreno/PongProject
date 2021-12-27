using UnityEngine;
using System.Collections;

namespace samochreno
{
    public class PlayAnimation : MonoBehaviour
    {
        [Header("Animator to use")]
        [SerializeField] private Animator anim;

        [Header("If enabled animation will trigger on OnEnable() with the delay below")]
        [SerializeField] private bool triggerOnEnable;

        [Header("If enabled animation will trigger on Start() with the delay below")]
        [SerializeField] private bool triggerOnStart;

        [Header("Delay in seconds")]
        [Range(0, 999)] [SerializeField] private float delay;

        [Header("Trigger to SetTrigger() (Leave empty if no trigger is supposed to play)")]
        [SerializeField] private string trigger;

        [Header("State to Play() (Leave empty if no trigger is supposed to play)")]
        [SerializeField] private string state;

        private void Start()
        {
            if (triggerOnStart)
                Play();
        }

        private void OnEnable()
        {
            if (triggerOnEnable)
                Play();
        }

        private void Play()
        {
            if (delay < float.Epsilon)
            {
                TryPlay();
            }
            else
            {
                StartCoroutine(Co());

                IEnumerator Co()
                {
                    yield return new WaitForSeconds(delay);
                    TryPlay();
                }
            }

            void TryPlay()
            {
                if (!string.IsNullOrWhiteSpace(trigger))
                    anim.SetTrigger(trigger);

                if (!string.IsNullOrWhiteSpace(state))
                    anim.SetTrigger(state);
            }
        }
    }
}
