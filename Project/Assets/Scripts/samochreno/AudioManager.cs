using UnityEngine;
using System;
using System.Collections;

namespace samochreno
{
    /// <summary>
    /// Manages playing, stoping, fading in and fading out audio.
    /// </summary>
    public class AudioManager : MonoBehaviour
    {
        private static AudioManager Singleton;
        [SerializeField] private Sound[] sounds;

        private void Awake()
        {
            if (Singleton == null)
                Singleton = this;
            else
                Destroy(this.gameObject);

            foreach (Sound s in sounds)
            {
                s.source = gameObject.AddComponent<AudioSource>();
                s.source.clip = s.clip;
                s.source.volume = s.volume;
                s.source.pitch = s.pitch;
                s.source.loop = s.loop;
            }
        }

        public static void Play(string t_soundName)
        {
            Sound s = Array.Find(Singleton.sounds, sound => sound.soundName == t_soundName);

            if (s == null)
            {
                Debug.LogError("Sound: " + t_soundName + " not found!");
                return;
            }

            s.source.Play();
        }

        public static void Stop(string t_soundName)
        {
            Sound s = Array.Find(Singleton.sounds, sound => sound.soundName == t_soundName);

            if (s == null)
            {
                Debug.LogError("Sound: " + t_soundName + " not found!");
                return;
            }

            s.source.Stop();
        }

        public static IEnumerator FadeIn(string t_soundName, float t_inputFadeTime)
        {
            Sound s = Array.Find(Singleton.sounds, sound => sound.soundName == t_soundName);

            if (s == null)
                Debug.LogError("Sound: " + t_soundName + " not found!");

            s.source.Play();
            s.source.volume = 0f;

            var timeElapsed = 0f;
            var fadeTime = t_inputFadeTime;

            while (timeElapsed < fadeTime)
            {
                s.source.volume = Mathf.Lerp(0f, s.volume, timeElapsed / fadeTime);
                timeElapsed += Time.deltaTime;
                yield return null;
            }
        }

        public static IEnumerator FadeOut(string t_soundName, float t_inputFadeTime)
        {
            Sound s = Array.Find(Singleton.sounds, sound => sound.soundName == t_soundName);

            if (s == null)
                Debug.LogError("Sound: " + t_soundName + " not found!");

            var timeElapsed = 0f;
            var fadeTime = t_inputFadeTime;

            while (timeElapsed < fadeTime)
            {
                s.source.volume = Mathf.Lerp(s.volume, 0f, timeElapsed / fadeTime);
                timeElapsed += Time.deltaTime;
                yield return null;
            }

            s.source.Stop();
            s.source.volume = s.volume;
        }
    }
}
