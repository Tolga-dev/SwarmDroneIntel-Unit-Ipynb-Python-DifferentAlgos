using System.Collections.Generic;
using UnityEngine;

namespace FireFlyAlgorithm
{
    public class FireflyAgent : MonoBehaviour
    {
        public float brightness; // Fitness value
        public float absorptionCoefficient = 1.0f; // Gamma
        public float attractionCoefficient = 0.5f; // Beta0
        public float movementSpeed = 1.0f;

        private List<FireflyAgent> _fireflies;
        public int id;
        public void Initialize(List<FireflyAgent> allFireflies)
        {
            _fireflies = allFireflies;
        }

        private void Update()
        {
            FireflyAgent bestTarget = FindBrightestFirefly();
            if (bestTarget != null && bestTarget != this)
            {
                MoveTowards(bestTarget);
            }
        }

        private FireflyAgent FindBrightestFirefly()
        {
            FireflyAgent brightest = null;
            foreach (var firefly in _fireflies)
            {
                if (firefly == this) continue;
                if (brightest == null || firefly.brightness > brightest.brightness)
                {
                    brightest = firefly;
                }
            }

            if (brightest == null) return null;
            return brightest;
        }

        private void MoveTowards(FireflyAgent target)
        {
            float distance = Vector3.Distance(transform.position, target.transform.position);
            if (distance > 0.1f) 
            {
                float attraction = Mathf.Max(attractionCoefficient * Mathf.Exp(-absorptionCoefficient * distance * distance), 0.1f);
                Vector3 direction = (target.transform.position - transform.position).normalized;
                transform.position += direction * (attraction * movementSpeed * Time.deltaTime);
            }
        }

    }
}