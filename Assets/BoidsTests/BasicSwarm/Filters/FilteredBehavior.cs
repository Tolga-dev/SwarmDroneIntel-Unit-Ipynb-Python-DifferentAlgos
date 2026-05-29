using UnityEngine;

namespace PreparationTests.BoidsTests.BasicSwarm.Filters
{
    [CreateAssetMenu(fileName = "FilteredBehavior", menuName = "So/FilteredBehavior", order = 0)]
    public abstract class FilteredBehavior : FlockBehavior
    {
        public ContextFilter filter;
    }
}