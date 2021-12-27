using UnityEngine;

namespace samochreno
{
    /// <summary>
    /// Useful for pixelart games. Pixelsnap is 1 divided by PPU of the pixelart.
    /// </summary>
    public class PixelSnapper : MonoBehaviour
    {
        [SerializeField] private double pixelSnap;

        private void Start() => PixelSnap();

        public void PixelSnap()
        {
            var newPosX = Mathf.Round(transform.position.x / (float)pixelSnap) * (float)pixelSnap;
            var newPosY = Mathf.Round(transform.position.y / (float)pixelSnap) * (float)pixelSnap;

            transform.position = new Vector2(newPosX, newPosY);
        }
    }
}
