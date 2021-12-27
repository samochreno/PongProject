using System;
using UnityEngine;

namespace samochreno
{
    /// <summary>
    /// Bindable input manager class.
    /// </summary>
    public class InputManager : MonoBehaviour
    {
        private static InputManager Singleton;
        public Keybindings keybindings;
        private bool xAxisInUse;
        private bool yAxisInUse;
        public static EventHandler OnControllerLeft;
        public static EventHandler OnControllerRight;
        public static EventHandler OnControllerUp;
        public static EventHandler OnControllerDown;

        private void Awake()
        {
            if (Singleton == null)
                Singleton = this;
            else
                Destroy(this.gameObject);

            if (PlayerPrefs.GetInt("FirstTimeLoadingKeybinds") == 0)
            {
                Reset();
                PlayerPrefs.SetInt("FirstTimeLoadingKeybinds", 1);
            }
            else if (PlayerPrefs.GetInt("FirstTimeLoadingKeybinds") == 1)
            {
                Load();
            }
        }

        private void OnEnable()
        {
            SaveSystem.OnGameSave += OnGameSave;
            SaveSystem.OnGameLoad += OnGameLoad;
            SaveSystem.OnGameReset += OnGameReset;
        }

        private void OnDisable()
        {
            SaveSystem.OnGameSave -= OnGameSave;
            SaveSystem.OnGameLoad -= OnGameLoad;
            SaveSystem.OnGameReset -= OnGameReset;
        }

        private void OnGameSave(object sender, EventArgs e) => Save();

        private void OnGameLoad(object sender, EventArgs e) => Load();

        private void OnGameReset(object sender, EventArgs e) => Reset();

        public static bool GetKey(string key) => Input.GetKey(Singleton.keybindings.CheckKey(key));

        public static bool GetKeyDown(string key) => Input.GetKeyDown(Singleton.keybindings.CheckKey(key));

        public static bool GetKeyUp(string key) => Input.GetKeyUp(Singleton.keybindings.CheckKey(key));

        private void Update()
        {
            if (Input.GetAxisRaw("Horizontal") > 0)
            {
                if (!xAxisInUse)
                {
                    if (OnControllerRight != null)
                        OnControllerRight(this, EventArgs.Empty);

                    xAxisInUse = true;
                }
            }

            if (Input.GetAxisRaw("Horizontal") < 0)
            {
                if (!xAxisInUse)
                {
                    if (OnControllerLeft != null)
                        OnControllerLeft(this, EventArgs.Empty);

                    xAxisInUse = true;
                }
            }

            if (Input.GetAxisRaw("Horizontal") == 0)
            {
                xAxisInUse = false;
            }

            if (Input.GetAxisRaw("Vertical") > 0)
            {
                if (!yAxisInUse)
                {
                    if (OnControllerRight != null)
                        OnControllerDown(this, EventArgs.Empty);

                    yAxisInUse = true;
                }
            }

            if (Input.GetAxisRaw("Vertical") < 0)
            {
                if (!yAxisInUse)
                {
                    if (OnControllerLeft != null)
                        OnControllerUp(this, EventArgs.Empty);

                    yAxisInUse = true;
                }
            }

            if (Input.GetAxisRaw("Vertical") == 0)
            {
                yAxisInUse = false;
            }
        }

        public static void Save()
        {
            Debug.Log("Saved keybinds.");

            foreach (var keybind in Singleton.keybindings.keybindArray)
            {
                PlayerPrefs.SetInt("Keybind" + keybind.name, ((int)keybind.keyCode));
            }
        }

        public static void Load()
        {
            Debug.Log("Loaded keybinds.");

            foreach (var keybind in Singleton.keybindings.keybindArray)
            {
                keybind.keyCode = KeyCode.None + PlayerPrefs.GetInt("Keybind" + keybind.name);
            }
        }

        public static void Reset()
        {
            Debug.Log("Reset keybinds.");

            foreach (var keybind in Singleton.keybindings.keybindArray)
            {
                PlayerPrefs.SetInt("Keybind" + keybind.name, ((int)keybind.defaultKeyCode));
            }
        }
    }
}
