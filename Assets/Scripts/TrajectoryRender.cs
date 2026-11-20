using UnityEngine;

namespace SimulationCourse
{
    [RequireComponent(typeof(LineRenderer))]
    public class TrajectoryRenderer : MonoBehaviour
    {
        [SerializeField] private int _pointsCount = 400;
        [SerializeField] private float _widthLine = 0.05f;
        [SerializeField] private float _dragCoefficient = 0.47f;
        [SerializeField] private float _airDensity = 1.225f;
        [SerializeField] private Vector3 _wind = Vector3.zero;

        private LineRenderer _lineRenderer;
        private Vector3[] _points;

        private void Awake()
        {
            _lineRenderer = GetComponent<LineRenderer>();
            _lineRenderer.useWorldSpace = true;
            _lineRenderer.startWidth = _widthLine;
            _lineRenderer.endWidth = _widthLine;
            _lineRenderer.material = new Material(Shader.Find("Sprites/Default"));

            _points = new Vector3[_pointsCount];
        }

        public Vector3 Draw(
            Vector3 startPosition,
            Vector3 startVelocity,
            float mass,
            float radius,
            float dragCoefficient,
            float airDensity,
            Vector3 wind)
        {
            float dt = Time.fixedDeltaTime;
            float safeMass = Mathf.Max(mass, 0.01f);
            float safeRadius = Mathf.Max(radius, 0.01f);
            float area = Mathf.PI * safeRadius * safeRadius;

            Vector3 p = startPosition;
            Vector3 v = startVelocity;
            int pointsUsed = 0;

            for (int i = 0; i < _pointsCount; i++)
            {
                _points[pointsUsed++] = p;

                Vector3 relativeVelocity = v - wind;

                Vector3 drag = -0.5f * airDensity * dragCoefficient
                    * area * relativeVelocity.magnitude * relativeVelocity;

                v += (Physics.gravity + drag / safeMass) * dt;

                Vector3 step = v * dt;

                if (step.sqrMagnitude > 0f &&
                    Physics.SphereCast(
                        p,
                        safeRadius,
                        step.normalized,
                        out RaycastHit hit,
                        step.magnitude,
                        ~0,
                        QueryTriggerInteraction.Ignore))
                {
                    if (pointsUsed < _pointsCount)
                        _points[pointsUsed++] = hit.point;

                    p = hit.point;
                    break;
                }

                p += step;
            }

            _lineRenderer.positionCount = pointsUsed;
            _lineRenderer.SetPositions(_points);

            return p;
        }
    }
}