using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

namespace PreparationTests.BoidsTests.BasicSwarm
{
    public class Flock : MonoBehaviour
    {
        public Transform minBounds;
        public Transform maxBounds; 

        public float agentSpeedMultiplier;
        public float neighborhoodRadius;
        
        public float avoidanceRadius;
        public float squareAvoidanceRadius;
        
        private float _maxAgentSpeedMagnitudeSquare;
        public float maxAgentSpeedMagnitude;

        public FlockBehavior flockBehavior;
        
        public FlockAgent agentPrefab;
        public List<FlockAgent> agents;
        public int agentAmount;
        
        public bool canShowGizmos;
        public bool canNeighborhoodRadius;
        public bool canAvoidanceRadius;

        public void Start()
        {
            for (int i = 0; i < agentAmount; i++)
            {
                var prefab = Instantiate(agentPrefab, GetRandomPosition(), Quaternion.Euler(Vector3.forward * Random.Range(0f, 360f)));
                agents.Add(prefab);
            }
            
            _maxAgentSpeedMagnitudeSquare = maxAgentSpeedMagnitude * maxAgentSpeedMagnitude;
            squareAvoidanceRadius = avoidanceRadius * avoidanceRadius;
            agentPrefab.gameObject.SetActive(false);
        }

        public void Update()
        {
            foreach (var agent in agents)
            {
                var detectedNeighbors = GetNeighBoors(agent);
                
                var movementVelocity = flockBehavior.CalculateMove(agent, detectedNeighbors, this);

                if (movementVelocity.sqrMagnitude > _maxAgentSpeedMagnitudeSquare)
                {
                    movementVelocity = movementVelocity.normalized * maxAgentSpeedMagnitude;
                }
                agent.Move(movementVelocity);
            }
        }

        private List<Transform> GetNeighBoors(FlockAgent agent)
        {
            List<Transform> context = new List<Transform>();
        
            var colliders = Physics.OverlapSphere(agent.transform.position, neighborhoodRadius);
            
            foreach (var detectedCollider in colliders)
            {
                if (detectedCollider != agent.flockAgentCollider)
                {
                    context.Add(detectedCollider.transform);
                }
            }

            return context;
        }

        private Vector3 GetRandomPositionFromVector()
        {
            var minBound = minBounds;
            var maxBound = maxBounds;

            var position = Vector3.zero;
            
            position.x = Random.Range(minBound.position.x,maxBound.position.x);
            position.y = Random.Range(minBound.position.y,maxBound.position.y);
            position.z = Random.Range(minBound.position.z,maxBound.position.z);
            return position;
        }
        
        private Vector3 GetRandomPosition()
        {
            Vector3 position;
            bool validPosition;
            int maxAttempts = 100;
            int attempt = 0;
            do
            {
                position = GetRandomPositionFromVector();
                validPosition = true;

                foreach (var agent in agents)
                {
                    if (Vector3.SqrMagnitude(agent.transform.position - position) < squareAvoidanceRadius)
                    {
                        validPosition = false;
                        break;
                    }
                }
                
                attempt++;
            }
            while (!validPosition && attempt < maxAttempts);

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