using UnityEngine;

namespace samochreno
{
    /// <summary>
    /// Allows you to play and stop particle systems through animation clips.
    /// </summary>
    public class AnimationParticles : MonoBehaviour
    {
        [SerializeField] private ParticleSystem particles;

        public void Play() => particles.Play();

        public void Stop() => particles.Stop();
    }
}
