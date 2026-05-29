using System.Collections.Generic;
using PreparationTests.BoidsTests.BasicSwarm.Filters;
using UnityEngine;

namespace PreparationTests.BoidsTests.BasicSwarm.Behaviours.MovementBehaviours
{
    [CreateAssetMenu(menuName = "So/AvoidanceBehavior")]
    public class AvoidanceBehavior : FilteredBehavior
    {
        public override Vector3 CalculateMove(FlockAgent agent, List<Transform> context, Flock flock)
        {
            if (context.Count == 0)
                return Vector3.zero;

            Vector3 avoidanceMove = Vector3.zero;
            int nAvoid = 0;
            List<Transform> filteredContext = (filter == null) ? context : filter.Filter(agent, context);
            foreach (Transform item in filteredContext)
            {
                if (Vector3.SqrMagnitude(item.position - agent.transform.position) < flock.squareAvoidanceRadius)
                {
                    nAvoid++;
                    avoidanceMove += agent.transform.position - item.position;
                }
            }
            if (nAvoid > 0)
                avoidanceMove /= nAvoid;

            return avoidanceMove;
        }
    }
}