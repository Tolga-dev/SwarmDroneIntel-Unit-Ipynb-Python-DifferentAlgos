using UnityEngine;
using Random = UnityEngine.Random;

namespace PreparationTests.BoidsTests.BasicBird
{
    public class FlockManager : MonoBehaviour
    {
        public Boid prefab;

        public int numberOfBoids;

        public Transform minBounds;
        public Transform maxBounds; 

        public bool canShowGizmos;
        public bool canNeighborhoodRadius;
        public bool canAvoidanceRadius;
        public void Start()
        {
            for (int i = 0; i < numberOfBoids; i++)
            {
                var created = Instantiate(prefab, GetRandomPosition(), Quaternion.identity);
                var boid = created.GetComponent<Boid>();
                boid.flockManager = this;
            }
            prefab.gameObject.SetActive(false);
        }

        private Vector3 GetRandomPosition()
        {
            var minBound = minBounds;
            var maxBound = maxBounds;

            var position = Vector3.zero;
            
            position.x = Random.Range(minBound.position.x,maxBound.position.x);
            position.y = Random.Range(minBound.position.y,maxBound.position.y);
            position.z = Random.Range(minBound.position.z,maxBound.position.z);
            return position;
        }

        private void OnDrawGizmos()
        {
            var minBound = minBounds;
            var maxBound = maxBounds;

            Vector3 min = minBound.position;
            Vector3 max = maxBound.position;

            Vector3 p1 = new Vector3(min.x, min.y, min.z);
            Vector3 p2 = new Vector3(max.x, min.y, min.z);
            Vector3 p3 = new Vector3(max.x, max.y, min.z);
            Vector3 p4 = new Vector3(min.x, max.y, min.z);
            Vector3 p5 = new Vector3(min.x, min.y, max.z);
            Vector3 p6 = new Vector3(max.x, min.y, max.z);
            Vector3 p7 = new Vector3(max.x, max.y, max.z);
            Vector3 p8 = new Vector3(min.x, max.y, max.z);

            Gizmos.color = Color.green;

            Gizmos.DrawLine(p1, p2);
            Gizmos.DrawLine(p2, p6);
            Gizmos.DrawLine(p6, p5);
            Gizmos.DrawLine(p5, p1);

            Gizmos.DrawLine(p4, p3);
            Gizmos.DrawLine(p3, p7);
            Gizmos.DrawLine(p7, p8);
            Gizmos.DrawLine(p8, p4);

            Gizmos.DrawLine(p1, p4);
            Gizmos.DrawLine(p2, p3);
            Gizmos.DrawLine(p6, p7);
            Gizmos.DrawLine(p5, p8);
        }
    }
}