using UnityEngine;
using Random = UnityEngine.Random;

namespace KalmanFilter.E1
{
    public class NoisySensor : MonoBehaviour
    {
        public float noiseAmount = 0.5f;
        public float zOffset = 1;
        public void Update()
        {
            Vector3 cleanPosition = new Vector3(Mathf.Sin(Time.time), 0, zOffset);
            Vector3 noise = new Vector3(
                Random.Range(-noiseAmount, noiseAmount),
                Random.Range(-noiseAmount, noiseAmount),
                Random.Range(-noiseAmount, noiseAmount)
            );

            transform.position = cleanPosition + noise;
        }
    }
}