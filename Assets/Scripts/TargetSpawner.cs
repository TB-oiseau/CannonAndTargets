using UnityEngine;

namespace SimulationCourse
{
    public class TargetSpawner : MonoBehaviour
    {
        [Header("Target Prefab")]
        [SerializeField] private GameObject _targetPrefab;

        [Header("Spawn Settings")]
        [SerializeField] private int _maxTargets = 5;
        [SerializeField] private float _spawnInterval = 2f;
        [SerializeField] private float _targetLifetime = 20f;

        [Header("Spawn Area")]
        [SerializeField] private float _spawnDistance = 15f;
        [SerializeField] private float _spawnHeight = 1.5f;
        [SerializeField] private float _horizontalSpread = 6f;
        [SerializeField] private float _minSpawnDistance = 3f;

        [Header("Ground")]
        [Tooltip("Высота верхней поверхности земли (у Plane в сцене y = 0.5).")]
        [SerializeField] private float _groundLevel = 0.5f;
        [Tooltip("Минимальный зазор между нижней точкой мишени и землёй.")]
        [SerializeField] private float _groundClearance = 0.3f;

        [Header("Target Physics")]
        [SerializeField] private float _minMass = 1f;
        [SerializeField] private float _maxMass = 5f;
        [SerializeField] private float _minRadius = 0.4f;
        [SerializeField] private float _maxRadius = 1f;
        [SerializeField] private float _minSpeed = 2f;
        [SerializeField] private float _maxSpeed = 5f;

        private float _spawnTimer;
        private int _activeTargets;

        private void Update()
        {
            _spawnTimer += Time.deltaTime;

            if (_spawnTimer >= _spawnInterval)
            {
                _spawnTimer = 0f;

                if (_activeTargets < _maxTargets)
                {
                    SpawnTarget();
                }
            }
        }

        private void SpawnTarget()
        {
            if (_targetPrefab == null)
            {
                Debug.LogError("TargetSpawner: не назначен Target Prefab!");
                return;
            }

            float mass = Random.Range(_minMass, _maxMass);
            float radius = Random.Range(_minRadius, _maxRadius);
            float speed = Random.Range(_minSpeed, _maxSpeed);

            // Нет свободного места — просто пропускаем этот спавн.
            // Раньше мишень появлялась "внутри" другой, и физика выталкивала их с огромной силой.
            if (!TryGetSpawnPosition(radius, out Vector3 spawnPosition))
            {
                return;
            }

            GameObject target = Instantiate(
                _targetPrefab,
                spawnPosition,
                Quaternion.identity
            );

            // Диаметр сферы-примитива равен 1, поэтому масштаб 2r.
            target.transform.localScale = Vector3.one * (2f * radius);

            Rigidbody rb = target.GetComponent<Rigidbody>();

            if (rb == null)
            {
                Debug.LogError("TargetSpawner: у мишени отсутствует Rigidbody!");
                Destroy(target);
                return;
            }

            rb.mass = mass;
            rb.useGravity = false;
            rb.linearDamping = 0f;
            rb.isKinematic = false;

            // Y заморожена (мишень "летит" на одной высоте), а вращение заморожено,
            // чтобы мишень не могла перевернуться и вонзиться углом в землю.
            rb.constraints = RigidbodyConstraints.FreezePositionY
                           | RigidbodyConstraints.FreezeRotation;

            // Масштаб уже изменился, а мишень ещё стоит на высоте _spawnHeight:
            // поднимаем её так, чтобы коллайдер целиком был над землёй.
            LiftAboveGround(target);

            // Только вдоль оси X: случайно влево или вправо, к пушке (ось Z) не летят.
            float side = Random.value < 0.5f ? -1f : 1f;
            Vector3 direction = new Vector3(side, 0f, 0f);

            rb.linearVelocity = direction * speed;

            _activeTargets++;

            TargetLifetime lifetime = target.AddComponent<TargetLifetime>();
            lifetime.Initialize(this, _targetLifetime);
        }

        private void LiftAboveGround(GameObject target)
        {
            // Без этого bounds посчитаются по старому масштабу.
            Physics.SyncTransforms();

            Collider[] colliders = target.GetComponentsInChildren<Collider>();
            if (colliders.Length == 0)
                return;

            Bounds bounds = colliders[0].bounds;
            for (int i = 1; i < colliders.Length; i++)
                bounds.Encapsulate(colliders[i].bounds);

            float minAllowedBottom = _groundLevel + _groundClearance;
            float lift = minAllowedBottom - bounds.min.y;

            if (lift > 0f)
            {
                target.transform.position += Vector3.up * lift;
            }
        }

        private bool TryGetSpawnPosition(float radius, out Vector3 position)
        {
            for (int i = 0; i < 30; i++)
            {
                Vector3 candidate = new Vector3(
                    Random.Range(-_horizontalSpread, _horizontalSpread),
                    _spawnHeight,
                    _spawnDistance + Random.Range(-5f, 5f)
                );

                Collider[] nearby = Physics.OverlapSphere(
                    candidate,
                    radius + _minSpawnDistance
                );

                bool occupied = false;

                foreach (Collider other in nearby)
                {
                    if (other.GetComponentInParent<TargetLifetime>() != null)
                    {
                        occupied = true;
                        break;
                    }
                }

                if (!occupied)
                {
                    position = candidate;
                    return true;
                }
            }

            position = default;
            return false;
        }

        public void NotifyTargetDestroyed()
        {
            _activeTargets = Mathf.Max(0, _activeTargets - 1);
        }
    }

    public class TargetLifetime : MonoBehaviour
    {
        private TargetSpawner _spawner;

        public void Initialize(TargetSpawner spawner, float lifetime)
        {
            _spawner = spawner;
            Destroy(gameObject, lifetime);
        }

        private void OnDestroy()
        {
            if (_spawner != null)
            {
                _spawner.NotifyTargetDestroyed();
            }
        }
    }
}
