using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;

namespace PreparationTests.BoidsTests.BasicBird
{
    public class Boid : MonoBehaviour
    {
        public float maxSpeed;
        
        public Vector3 velocity;
        public Vector3 acceleration;
        public Vector3 baseRotation;
        public float neighborhoodRadius;
        public float avoidanceRadius;
        
        public FlockManager flockManager; 
        
        public float maxForce = .03f;
        

        private void Start()
        {
            
            baseRotation = transform.rotation.eulerAngles;
            var angleX = Random.Range(0, Mathf.PI * 2);
            var angleY = Random.Range(0, Mathf.PI * 2);
            var angleZ = Random.Range(0, Mathf.PI * 2);

            transform.rotation = Quaternion.Euler(new Vector3(angleX, angleY, angleZ) + baseRotation);

            velocity = new Vector3(Mathf.Cos(angleX) * Mathf.Sin(angleY), Mathf.Sin(angleX), Mathf.Cos(angleX) * Mathf.Cos(angleY));
            acceleration = new Vector3(Mathf.Cos(angleX) * Mathf.Sin(angleY), Mathf.Sin(angleX), Mathf.Cos(angleX) * Mathf.Cos(angleY));
        }
        
        public void Update()
        {
            var boids = GetBoidsFromCircle();
            Flocking(boids);
            UpdateVelocity();
            UpdatePosition();
            UpdateRotation();
            StayInBounds();
        }

        public void Flocking(List<Boid> boids)
        {
            if(boids.Count == 0) return;
            
            var separation = Separation(boids);
            var alignment = Alignment(boids);
            var cohesion = Cohesion(boids);
            var af = AvoidanceForce();

            acceleration = separation + alignment + cohesion + af;
        }

        private Vector3 AvoidanceForce()
        {
            Vector3 steer = Vector3.zero;
            Collider[] obstacles = Physics.OverlapSphere(transform.position, avoidanceRadius);

            foreach (Collider obstacle in obstacles)
            {
                Vector3 directionAwayFromObstacle = transform.position - obstacle.transform.position;
                float distance = directionAwayFromObstacle.magnitude;
                if (distance > 0)
                {
                    directionAwayFromObstacle /= distance;
                    steer += directionAwayFromObstacle / distance; 
                }
            }

            steer = Vector3.ClampMagnitude(steer, maxForce);
            return steer;
        }
        
        private Vector3 Separation(List<Boid> boids)
        {
            var smallerOnes = boids.Where(boid => DistanceTo(boid) <= neighborhoodRadius / 2).ToList();

            if (smallerOnes.Count == 0) return Vector3.zero;
            
            var direction = Vector3.zero;
            foreach (var boid in boids)
            {
                var difference = transform.position - boid.transform.position;
                direction += difference.normalized / difference.magnitude;
            }
            direction /= boids.Count();
            var steer = Steer(direction.normalized * maxSpeed);
            
            return steer;
        }
        
        private Vector3 Alignment(List<Boid> boids)
        {
            var resultVelocity = Vector3.zero;
            foreach (var boid in boids)
            {
                resultVelocity += boid.velocity;
            }
            resultVelocity /= boids.Count;
            
            var steer = Steer(resultVelocity.normalized * maxSpeed);
            return steer;
        }

        private Vector3 Steer(Vector3 desired)
        {
            var steer = desired - velocity;
            steer = LimitSpeed(steer, maxForce);

            return steer;
        }
        
        private Vector3 Cohesion(List<Boid> boids)
        {
            var resultVelocity = Vector3.zero;
            foreach (var boid in boids)
            {
                resultVelocity += boid.transform.position;
            }
            resultVelocity /= boids.Count;
            resultVelocity -= transform.position;
            
            var steer = Steer(resultVelocity.normalized * maxSpeed);
            return steer;
        }
 
        private List<Boid> GetBoidsFromCircle()
        {
            Collider[] results = Physics.OverlapSphere(transform.position, neighborhoodRadius);

            var boids = new List<Boid>();
            
            foreach (var result in results)
            {
                if (result == null) 
                    continue;
                
                var boid = result.GetComponent<Boid>();
                
                if(boid == this)
                    continue;
                
                boids.Add(boid);
            }
            
            return boids;
        }

        private void UpdateRotation()
        {
            if (velocity != Vector3.zero) 
            {
                transform.rotation = Quaternion.LookRotation(velocity, Vector3.up);
            }
        }
        
        private void UpdatePosition()
        {
            transform.position += velocity * Time.deltaTime;
        }

        private void UpdateVelocity()
        {
            velocity += acceleration;
            velocity = LimitSpeed(velocity, maxSpeed);
        }
        private Vector3 LimitSpeed(Vector3 speed, float maxSpeedVal)
        {
            if (speed.magnitude > maxSpeedVal * maxSpeedVal)
            {
                speed = speed.normalized * maxSpeedVal;
            }

            return speed;
        }
        
        public void StayInBounds()
        {
            var minBound = flockManager.minBounds;
            var maxBound = flockManager.maxBounds;
            
            var position = transform.position;
            
            if (position.x > maxBound.position.x)
                position.x = minBound.position.x;
            else if (position.x < minBound.position.x)
                position.x = maxBound.position.x;
            
            if (position.y > maxBound.position.y)
                position.y = minBound.position.y;
            else if (position.y < minBound.position.y)
                position.y = maxBound.position.y;

            if (position.z > maxBound.position.z)
                position.z = minBound.position.z;
            else if (position.z < minBound.position.z)
                position.z = maxBound.position.z;

            transform.position = position;
        }
        private float DistanceTo(Boid boid)
        {
            return Vector3.Distance(boid.transform.position, transform.position);
        }

        void OnDrawGizmos()
        {
            if (flockManager.canShowGizmos)
            {
                if (flockManager.canNeighborhoodRadius)
                {
                    Gizmos.color = Color.green;
                    Gizmos.DrawWireSphere(transform.position, neighborhoodRadius);
                }

                if (flockManager.canAvoidanceRadius)
                {
                    Gizmos.color = Color.red;
                    Gizmos.DrawWireSphere(transform.position, avoidanceRadius);
                }
            }

        }
    }
}
