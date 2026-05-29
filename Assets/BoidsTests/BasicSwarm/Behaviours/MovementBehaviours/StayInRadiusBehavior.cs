using System.Collections.Generic;
using UnityEngine;

namespace PreparationTests.BoidsTests.BasicSwarm.Behaviours.MovementBehaviours
{
    [CreateAssetMenu(menuName = "So/StayInRadiusBehavior")]
    public class StayInRadiusBehavior : FlockBehavior
    {
        public override Vector3 CalculateMove(FlockAgent agent, List<Transform> context, Flock flock)
        {
            return StayInBounds(agent, flock);
        }

        private Vector3 StayInBounds(FlockAgent agent, Flock flockManager)
        {
            Vector3 position = agent.transform.position;
            Vector3 correction = Vector3.zero;

            Vector3 minBound = flockManager.minBounds.position;
            Vector3 maxBound = flockManager.maxBounds.position;

            if (position.x > maxBound.x)
                correction.x = minBound.x - position.x;
            else if (position.x < minBound.x)
                correction.x = maxBound.x - position.x;

            if (position.y > maxBound.y)
                correction.y = minBound.y - position.y;
            else if (position.y < minBound.y)
                correction.y = maxBound.y - position.y;

            if (position.z > maxBound.z)
                correction.z = minBound.z - position.z;
            else if (position.z < minBound.z)
                correction.z = maxBound.z - position.z;

            return correction;
        }

        
    }
}