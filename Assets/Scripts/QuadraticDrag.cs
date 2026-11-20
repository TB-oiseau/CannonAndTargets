using UnityEngine;

namespace SimulationCourse
{
    [RequireComponent(typeof(Rigidbody))]
    public class QuadraticDrag : MonoBehaviour
    {
        [SerializeField] private float _lifetime = 20f;
        [SerializeField] private float _mass = 1f;
        [SerializeField] private float _radius = 0.1f;
        [SerializeField] private float _dragCoefficient = 0.47f;
        [SerializeField] private float _airDensity = 1.225f;
        [SerializeField] private Vector3 _wind = Vector3.zero;

        private Rigidbody _rb;
        private float _area;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody>();
            Destroy(gameObject, _lifetime);
        }

        private void FixedUpdate()
        {
            Vector3 vRel = _rb.linearVelocity - _wind;
            float speed = vRel.magnitude;

            Vector3 drag = -0.5f * _airDensity * _dragCoefficient
                * _area * speed * vRel;

            _rb.AddForce(drag, ForceMode.Force);
        }

        public void SetPhysicalParams(
            float mass,
            float radius,
            float dragCoefficient,
            float airDensity,
            Vector3 wind,
            Vector3 initialVelocity)
        {
            _mass = Mathf.Max(0.01f, mass);
            _radius = Mathf.Max(0.01f, radius);
            _dragCoefficient = dragCoefficient;
            _airDensity = airDensity;
            _wind = wind;

            transform.localScale = Vector3.one * (2f * _radius);

            _rb.mass = _mass;
            _rb.linearDamping = 0f;
            _rb.useGravity = true;
            _rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            _rb.linearVelocity = initialVelocity;

            _area = Mathf.PI * _radius * _radius;
        }
    }
}