using System.Collections.Generic;
using UnityEngine;

namespace PreparationTests.BoidsTests.BasicSwarm
{
    public abstract class FlockBehavior : ScriptableObject
    {
        public abstract Vector3 CalculateMove(FlockAgent agent, List<Transform> context, Flock flock);
        
    }
}