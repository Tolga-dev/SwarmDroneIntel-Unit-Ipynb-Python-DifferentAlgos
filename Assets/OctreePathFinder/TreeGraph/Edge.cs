using OctreeLearning;
using UnityEngine;

namespace OctreePath.Scripts.TreeGraph
{
    public class Edge {
        public readonly OcTreeNode A, B;
        public float EdgeWeight;
        public Edge(OcTreeNode a, OcTreeNode b) {
            this.A = a;
            this.B = b;
            EdgeWeight = GetDistance(a.Bounds.center, b.Bounds.center);
        }
        public override bool Equals(object obj) {
            return obj is Edge other && ((A == other.A && B == other.B) || (A == other.B && B == other.A));
        }
        
        public override int GetHashCode() => A.GetHashCode() ^ B.GetHashCode();

        private float GetDistance(Vector3 startPosition, Vector3 targetPosition)
        {
            return Vector3.Distance(startPosition, targetPosition);
        }
    }

}