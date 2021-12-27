using UnityEngine;
using System;
using System.Collections;

namespace samochreno
{
    /// <summary>
    /// Invokes saving, loading and reseting on all object that subscribe to this.
    /// <para/>
    /// Copy and paste the example code to save, load and reset your object.
    /// </summary>

    // using System;
    //
    // private void OnEnable()
    // {
    //     SaveSystem.OnGameSave += OnGameSave;
    //     SaveSystem.OnGameLoad += OnGameLoad;
    //     SaveSystem.OnGameReset += OnGameReset;
    // }
    // private void OnDisable()
    // {
    //     SaveSystem.OnGameSave -= OnGameSave;
    //     SaveSystem.OnGameLoad -= OnGameLoad;
    //     SaveSystem.OnGameReset -= OnGameReset;
    // }
    // private void OnGameSave(object sender, EventArgs e)
    // {
    //  
    // }
    // private void OnGameLoad(object sender, EventArgs e)
    // {
    //  
    // }
    // private void OnGameReset(object sender, EventArgs e)
    // {
    //  
    // } 
    
    public class SaveSystem : MonoBehaviour
    {
        private static SaveSystem Singleton;
        public static EventHandler OnGameSave;
        public static EventHandler OnGameLoad;
        public static EventHandler OnGameReset;

        private void Awake()
        {
            if(Singleton == null) Singleton = this;
            else Destroy(this.gameObject);
        }

        public static void Save() => OnGameSave?.Invoke(Singleton, EventArgs.Empty);

        public static void Load() => OnGameLoad?.Invoke(Singleton, EventArgs.Empty);

        public static void Reset()
        {
            OnGameReset?.Invoke(Singleton, EventArgs.Empty);
            Singleton.StartCoroutine(CoReset());
        }

        private static IEnumerator CoReset()
        {
            yield return null;
            Load();
        }
    }
}
