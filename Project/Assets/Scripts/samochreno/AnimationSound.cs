using UnityEngine;

namespace samochreno
{
    /// <summary>
    /// Allows you to play sounds through animation clips.
    /// </summary>
    public class AnimationSound : MonoBehaviour
    {
        public void PlaySound(string t_soundName) => AudioManager.Play(t_soundName);

        public void StopSound(string t_soundName) => AudioManager.Stop(t_soundName);

        public void FadeIn(string t_soundName, float t_inputFadeTime) => StartCoroutine(AudioManager.FadeIn(t_soundName, t_inputFadeTime));

        public void FadeOut(string t_soundName, float t_inputFadeTime) => StartCoroutine(AudioManager.FadeOut(t_soundName, t_inputFadeTime));
    }
}