
using TMPro;
using UnityEngine;

namespace SimulationCourse
{
    public class HitCounter : MonoBehaviour
    {
        [SerializeField] private TMP_Text _counterText;

        private int _hits;

        private void Start()
        {
            UpdateCounter();
        }

        public void RegisterHit()
        {
            _hits++;
            UpdateCounter();

            Debug.Log("Попаданий по мишеням: " + _hits);
        }

        private void UpdateCounter()
        {
            if (_counterText != null)
            {
                _counterText.text = "Попадания: " + _hits;
            }
        }
    }
}
