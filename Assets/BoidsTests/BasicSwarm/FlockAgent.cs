using UnityEngine;
using Object = UnityEngine.Object;

namespace PreparationTests.BoidsTests.BasicSwarm
{
    public class FlockAgent : MonoBehaviour
    {
        public Flock flock;
        public Vector3 currentVelocity;
        public Collider flockAgentCollider;

        public void Move(Vector3 velocity)
        {
            currentVelocity = velocity;
            transform.up = velocity;
            transform.position += currentVelocity * Time.deltaTime;
        }
        
        void OnDrawGizmos()
        {
            if (flock.canShowGizmos)
            {
                if (flock.canNeighborhoodRadius)
                {
                    Gizmos.color = Color.green;
                    Gizmos.DrawWireSphere(transform.position, flock.neighborhoodRadius);
                }

                if (flock.canAvoidanceRadius)
                {
                    Gizmos.color = Color.red;
                    Gizmos.DrawWireSphere(transform.position, flock.avoidanceRadius);
                }
            }

        }
    }
}