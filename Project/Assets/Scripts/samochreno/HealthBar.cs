using UnityEngine;
using UnityEngine.UI;

namespace samochreno
{
    /// <summary>
    /// Health bar class.
    /// </summary>
    public class HealthBar : MonoBehaviour
    {
        private Slider slider;

        private void Awake()
        {
            slider = GetComponent<Slider>();
        }

        public void SetHealth(int maxHealth, int health)
        {
            slider.maxValue = maxHealth;
            slider.value = health;
        }
    }
}
