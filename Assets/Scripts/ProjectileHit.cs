
using UnityEngine;

namespace SimulationCourse
{
    public class ProjectileHit : MonoBehaviour
    {
        private bool _hasHit;

        private void OnCollisionEnter(Collision collision)
        {
            if (_hasHit)
                return;

            TargetLifetime target = 
                collision.gameObject.GetComponentInParent<TargetLifetime>();

            if (target != null)
            {
                _hasHit = true;

                HitCounter counter = FindFirstObjectByType<HitCounter>();

                if (counter != null)
                {
                    counter.RegisterHit();
                }

                Destroy(collision.gameObject);
                Destroy(gameObject);
            }
        }
    }
}
