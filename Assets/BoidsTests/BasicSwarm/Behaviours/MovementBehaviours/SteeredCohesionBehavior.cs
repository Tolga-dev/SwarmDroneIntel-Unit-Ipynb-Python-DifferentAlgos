using System.Collections.Generic;
using PreparationTests.BoidsTests.BasicSwarm.Filters;
using UnityEngine;

namespace PreparationTests.BoidsTests.BasicSwarm.Behaviours.MovementBehaviours
{
    [CreateAssetMenu(menuName = "So/SteeredCohesion")]
    public class SteeredCohesionBehavior : FilteredBehavior
    {
        Vector3 _currentVelocity;
        public float agentSmoothTime = 0.5f;

        public override Vector3 CalculateMove(FlockAgent agent, List<Transform> context, Flock flock)
        {
            if (context.Count == 0)
                return Vector3.zero;

            var cohesionMove = Vector3.zero;
            var filteredContext = (filter == null) ? context : filter.Filter(agent, context);
            foreach (var item in filteredContext)
            {
                cohesionMove += item.position;
            }
            cohesionMove /= context.Count;

            cohesionMove -= agent.transform.position;
            cohesionMove = Vector3.SmoothDamp(agent.transform.up, cohesionMove, ref _currentVelocity, agentSmoothTime);
            return cohesionMove;
        }
    }
}