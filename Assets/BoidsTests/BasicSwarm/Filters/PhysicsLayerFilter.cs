using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace PreparationTests.BoidsTests.BasicSwarm.Filters
{
    [CreateAssetMenu(menuName = "So/Filter/Physics Layer")]
    public class PhysicsLayerFilter : ContextFilter
    {
        public LayerMask currentMask;
        
        public override List<Transform> Filter(FlockAgent agent, List<Transform> original)
        {
            return original.Where(transform => currentMask == (currentMask | (1 << transform.gameObject.layer))).ToList();
        }
    }
}