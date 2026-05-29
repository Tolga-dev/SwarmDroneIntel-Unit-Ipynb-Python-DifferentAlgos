namespace KalmanFilter.E1
{
    public class KalmanFilter1D
    {
        private float A, B, H, Q, R;
        private float x, P;

        public KalmanFilter1D(float processNoise, float measurementNoise)
        {
            A = 1f;  // State transition
            B = 0f;  // No control input
            H = 1f;  // Measurement function
            Q = processNoise;   // Process noise
            R = measurementNoise;  // Measurement noise

            x = 0f;  // Initial estimate
            P = 1f;  // Initial covariance
        }

        public void Predict()
        {
            x = A * x;
            P = A * P * A + Q;
        }

        public void Update(float measurement)
        {
            float K = P * H / (H * P * H + R);
            x = x + K * (measurement - H * x);
            P = (1 - K * H) * P;
        }

        public float GetEstimate() => x;

        public void SetState(float newX)
        {
            x = newX;
        }
    }
}