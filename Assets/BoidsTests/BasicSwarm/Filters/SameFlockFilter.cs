using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace PreparationTests.BoidsTests.BasicSwarm.Filters
{
    [CreateAssetMenu(menuName = "So/Filter/Same Flock Layer")]
    public class SameFlockFilter : ContextFilter
    {
        public override List<Transform> Filter(FlockAgent agent, List<Transform> original)
        {
            return original.Where(transform => agent == transform.GetComponent<FlockAgent>()).ToList();
        }
    }
}