using UnityEngine;
using System;

namespace samochreno
{
    [Serializable]
    public class Keybind
    {
        public string name;
        public KeyCode keyCode;
        public KeyCode defaultKeyCode;
    }

    /// <summary>
    /// Scriptable object class holding all keybind data.
    /// </summary>
    [CreateAssetMenu(fileName = "Keybindings", menuName = "ScriptableObjects/Keybindings")]
    public class Keybindings : ScriptableObject
    {
        public Keybind[] keybindArray;

        public KeyCode CheckKey(string key)
        {
            foreach (var keybind in keybindArray)
            {
                if (keybind.name == key)
                    return keybind.keyCode;
            }

            throw new Exception("Invalid key name.");
        }
    }
}
