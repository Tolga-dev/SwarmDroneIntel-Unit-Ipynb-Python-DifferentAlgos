using UnityEngine;
using Random = UnityEngine.Random;

namespace PreparationTests.PsoTests.BasicPsoTests
{
    public class BasicPso : MonoBehaviour
    {
        private const int ParticleCount = 150;
        
        [SerializeField] private GameObject particlePrefab;
        [SerializeField] private GameObject target;
        
        private readonly GameObject[] _particles = new GameObject[ParticleCount];

        private readonly Vector3[] _personalBestPositions = new Vector3[ParticleCount];
        private readonly float[] _personalBestValues = new float[ParticleCount];
        
        private const float CognitiveCoefficient = 1.494f;
        private const float SocialCoefficient = 1.494f;
        private const float DeltaTime = 0.001f;
        
        private Vector3 _globalBestPosition;
        private Vector3 _lastTargetPosition;
        
        private float _inertiaWeight = 0.95f;
        private float _globalBestValue = float.MaxValue;

        private void Start()
        {
            InitializeParticles();
            InitializeBestValues();
        }

        private void Update()
        {
            if (_inertiaWeight > 0.4f) _inertiaWeight -= 0.001f;
            UpdateParticles();

            if (target.transform.position != _lastTargetPosition)
            {
                ResetParticles();
            }

            _lastTargetPosition = target.transform.position;
        }

        private void InitializeParticles()
        {
            for (int i = 0; i < ParticleCount; i++)
            {
                var particle = Instantiate(particlePrefab);
                particle.transform.position = new Vector3(
                    Random.Range(-4f, 4f),
                    Random.Range(1f, 9f),
                    Random.Range(-4f, 4f)
                );
                var rb = particle.GetComponent<Rigidbody>();
                rb.velocity = Random.insideUnitSphere * 20f;
                rb.mass = Random.Range(0f, 20f);
                _particles[i] = particle;
            }
        }

        private void InitializeBestValues()
        {
            for (int i = 0; i < ParticleCount; i++)
            {
                _personalBestValues[i] = float.MaxValue;
            }
        }

        private void ResetParticles()
        {
            _globalBestValue = float.MaxValue;

            for (int i = 0; i < ParticleCount; i++)
            {
                _personalBestValues[i] = float.MaxValue;
                var rb = _particles[i].GetComponent<Rigidbody>();
                rb.velocity = Random.insideUnitSphere * 20f;
            }
        }

        private void UpdateParticles()
        {
            for (int i = 0; i < ParticleCount; i++)
            {
                var rb = _particles[i].GetComponent<Rigidbody>();
                var currentPosition = _particles[i].transform.position;
                var velocity = rb.velocity;

                var newVelocity = _inertiaWeight * velocity +
                                  CognitiveCoefficient * Random.value * (_personalBestPositions[i] - currentPosition) +
                                  SocialCoefficient * Random.value * (_globalBestPosition - currentPosition);

                rb.velocity = newVelocity;
                _particles[i].transform.position += newVelocity * DeltaTime;

                var currentValue = ObjectiveFunction(currentPosition);

                if (currentValue < _personalBestValues[i])
                {
                    _personalBestValues[i] = currentValue;
                    _personalBestPositions[i] = currentPosition;
                }

                if (currentValue < _globalBestValue)
                {
                    _globalBestValue = currentValue;
                    _globalBestPosition = currentPosition;
                }
            }
        }

        private float ObjectiveFunction(Vector3 position)
        {
            var offset = position - target.transform.position;
            return offset.sqrMagnitude;
        }
    }
}
