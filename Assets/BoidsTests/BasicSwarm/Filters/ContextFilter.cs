using System.Collections.Generic;
using UnityEngine;

namespace PreparationTests.BoidsTests.BasicSwarm.Filters
{
    public abstract class ContextFilter : ScriptableObject
    {
        public abstract List<Transform> Filter(FlockAgent agent,List<Transform> original);
    }
}