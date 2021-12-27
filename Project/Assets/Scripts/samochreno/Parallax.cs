using UnityEngine;
using System;

namespace samochreno
{
    /// <summary>
    /// Basic parallax class.
    /// </summary>
    public class Parallax : MonoBehaviour
    {
        [Serializable]
        private class Layer
        {
            public GameObject sprite;
            public float parallaxValue;
        }

        [SerializeField] private Layer[] layers;
        private float startPositionX;

        private float Travel { get => Camera.main.transform.position.x - startPositionX; }

        private void Awake()
        {
            startPositionX = layers[0].sprite.transform.position.x;
            Disable();
        }

        private void FixedUpdate()
        {
            foreach (Layer layer in layers)
                layer.sprite.transform.position = new Vector3(startPositionX + Travel * layer.parallaxValue, layer.sprite.transform.position.y, 0);
        }

        public void Disable()
        {
            foreach (Layer layer in layers)
                layer.sprite.SetActive(false);
        }

        public void Enable()
        {
            foreach (Layer layer in layers)
                layer.sprite.SetActive(true);
        }
    }
}
