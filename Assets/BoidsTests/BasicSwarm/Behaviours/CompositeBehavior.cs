using System.Collections.Generic;
using UnityEngine;

namespace PreparationTests.BoidsTests.BasicSwarm.Behaviours
{
    [CreateAssetMenu(menuName = "So/CompositeBehavior")]
    public class CompositeBehavior : FlockBehavior
    {
        public FlockBehavior[] behaviors;
        public float[] weights;

        public override Vector3 CalculateMove(FlockAgent agent, List<Transform> context, Flock flock)
        {
            if(weights.Length != behaviors.Length)
            {
                Debug.LogError("Data mismatch in " + name, this);
                return Vector3.zero;
            }

            Vector3 move = Vector3.zero;

            for (int i = 0; i < behaviors.Length; i++)
            {
                Vector3 partialMove = behaviors[i].CalculateMove(agent, context, flock) * weights[i];

                if (partialMove != Vector3.zero)
                {
                    move += LimitSpeed(partialMove, i);
                }
            }
            return move;
        }

        private Vector3 LimitSpeed(Vector3 partialMove, int i)
        {
            if (partialMove.sqrMagnitude > weights[i] * weights[i])
            {
                partialMove.Normalize();
                partialMove *= weights[i];
            }

            return partialMove;
        }
    }
}