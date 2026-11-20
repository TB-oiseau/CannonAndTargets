
using UnityEngine;

namespace SimulationCourse
{
    public class CannonController : MonoBehaviour
    {
        [Header("Cannon")]
        [SerializeField] private Transform _muzzle;
        [SerializeField] private float _moveSpeed = 5f;
        [SerializeField] private float _rotationSpeed = 60f;

        [Header("Projectile")]
        [SerializeField] private GameObject _projectilePrefab;
        [SerializeField] private float _muzzleSpeed = 35f;
        [SerializeField] private float _minMass = 2f;
        [SerializeField] private float _maxMass = 6f;
        [SerializeField] private float _minRadius = 0.1f;
        [SerializeField] private float _maxRadius = 0.2f;

        [Header("Trajectory")]
        [SerializeField] private TrajectoryRenderer _trajectoryRenderer;
        [SerializeField] private float _dragCoefficient = 0.47f;
        [SerializeField] private float _airDensity = 1.225f;
        [SerializeField] private Vector3 _wind = Vector3.zero;

        private float _currentMass;
        private float _currentRadius;

        private void Start()
        {
            ChooseProjectileParameters();
        }

        private void Update()
        {
            MoveCannon();
            RotateCannon();
            UpdateTrajectory();

            if (Input.GetKeyDown(KeyCode.Space))
            {
                Fire();
            }
        }

        private void MoveCannon()
        {
            float horizontal = 0f;
            float vertical = 0f;

            if (Input.GetKey(KeyCode.A))
                horizontal -= 1f;

            if (Input.GetKey(KeyCode.D))
                horizontal += 1f;

            if (Input.GetKey(KeyCode.S))
                vertical -= 1f;

            if (Input.GetKey(KeyCode.W))
                vertical += 1f;

            Vector3 movement = new Vector3(horizontal, 0f, vertical);

            if (movement.sqrMagnitude > 1f)
                movement.Normalize();

            transform.position += movement * _moveSpeed * Time.deltaTime;
        }

        private void RotateCannon()
        {
            float rotation = 0f;

            if (Input.GetKey(KeyCode.Q))
                rotation -= 1f;

            if (Input.GetKey(KeyCode.E))
                rotation += 1f;

            transform.Rotate(
                Vector3.up,
                rotation * _rotationSpeed * Time.deltaTime,
                Space.World
            );
        }

        private void ChooseProjectileParameters()
        {
            _currentMass = Random.Range(_minMass, _maxMass);
            _currentRadius = Random.Range(_minRadius, _maxRadius);
        }

        private Vector3 GetLaunchPosition()
        {
            return _muzzle.position
                + _muzzle.forward * (_currentRadius + 0.02f);
        }

        private Vector3 GetLaunchVelocity()
        {
            return _muzzle.forward * _muzzleSpeed;
        }

        private void UpdateTrajectory()
        {
            if (_trajectoryRenderer == null || _muzzle == null)
                return;

            _trajectoryRenderer.Draw(
                GetLaunchPosition(),
                GetLaunchVelocity(),
                _currentMass,
                _currentRadius,
                _dragCoefficient,
                _airDensity,
                _wind
            );
        }

        private void Fire()
        {
            if (_projectilePrefab == null || _muzzle == null)
                return;

            Vector3 launchPosition = GetLaunchPosition();
            Vector3 launchVelocity = GetLaunchVelocity();

            GameObject projectile = Instantiate(
                _projectilePrefab,
                launchPosition,
                _muzzle.rotation
            );

            QuadraticDrag drag = projectile.GetComponent<QuadraticDrag>();

            if (drag == null)
            {
                Debug.LogError(
                    "У префаба снаряда отсутствует QuadraticDrag!"
                );

                Destroy(projectile);
                return;
            }

            drag.SetPhysicalParams(
                _currentMass,
                _currentRadius,
                _dragCoefficient,
                _airDensity,
                _wind,
                launchVelocity
            );

            ChooseProjectileParameters();
            UpdateTrajectory();
        }
    }
}
