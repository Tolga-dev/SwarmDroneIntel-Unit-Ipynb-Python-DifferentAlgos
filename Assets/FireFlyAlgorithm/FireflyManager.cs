using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

namespace FireFlyAlgorithm
{
    using System.Collections.Generic;
    using UnityEngine;

    public class FireflyManager : MonoBehaviour
    {
        public GameObject fireflyPrefab;
        public int numberOfFireflies = 10;
        public Vector3 spawnArea = new Vector3(10, 10, 10);

        private readonly List<FireflyAgent> _fireflies = new List<FireflyAgent>();

        private void Start()
        {
            SpawnFireflies();
        }

        private void SpawnFireflies()
        {
            for (int i = 0; i < numberOfFireflies; i++)
            {
                Vector3 randomPosition = new Vector3(
                    Random.Range(-spawnArea.x / 2, spawnArea.x / 2),
                    Random.Range(-spawnArea.y / 2, spawnArea.y / 2),
                    Random.Range(-spawnArea.z / 2, spawnArea.z / 2)
                );

                GameObject fireflyObject = Instantiate(fireflyPrefab, randomPosition, Quaternion.identity);
                FireflyAgent agent = fireflyObject.GetComponent<FireflyAgent>();
                agent.id = i;
                agent.brightness = Random.Range(0.1f, 1.0f);
                _fireflies.Add(agent);

            }

            foreach (var firefly in _fireflies)
            {
                firefly.Initialize(_fireflies);
            }
        }
    }

}