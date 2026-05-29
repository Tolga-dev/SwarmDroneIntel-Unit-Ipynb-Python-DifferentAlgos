using UnityEngine;

namespace KalmanFilter.E1
{
    public class KalmanPositionFilter : MonoBehaviour
    {
        public Transform noisySource; // Simulated noisy sensor (e.g. an empty GameObject with random movement)
    
        private KalmanFilter1D filterX;
        private KalmanFilter1D filterY;
        private KalmanFilter1D filterZ;

        void Start()
        {
            float processNoise = 0.01f;
            float measurementNoise = 1f;

            filterX = new KalmanFilter1D(processNoise, measurementNoise);
            filterY = new KalmanFilter1D(processNoise, measurementNoise);
            filterZ = new KalmanFilter1D(processNoise, measurementNoise);

            filterX.SetState(noisySource.position.x);
            filterY.SetState(noisySource.position.y);
            filterZ.SetState(noisySource.position.z);
        }

        void Update()
        {
            Vector3 noisyPos = noisySource.position;

            filterX.Predict();
            filterY.Predict();
            filterZ.Predict();

            filterX.Update(noisyPos.x);
            filterY.Update(noisyPos.y);
            filterZ.Update(noisyPos.z);

            Vector3 filteredPos = new Vector3(
                filterX.GetEstimate(),
                filterY.GetEstimate(),
                filterZ.GetEstimate()
            );

            transform.position = filteredPos;
        }
    }
}