using UnityEngine;

namespace RRT.Path
{
    public class RttConfig
    {
        public RttConfig(TreeNode.Tree treeRrt, Vector3 searchAreaMax, Vector3 searchAreaMin, LayerMask obstacleLayerMask,
            GameObject goTarget, float maxBranchLength, bool onlySearch2D)
        {
            Tree = treeRrt;
            SearchAreaMax = searchAreaMax;
            SearchAreaMin = searchAreaMin;
            ObstacleLayerMask = obstacleLayerMask;
            GOTarget = goTarget;
            MAXBranchLength = maxBranchLength;
            OnlySearch2D = onlySearch2D;
        }
        
        public TreeNode.Tree Tree { get; }
        public Vector3 SearchAreaMax { get; }
        public Vector3 SearchAreaMin { get; }
        public LayerMask ObstacleLayerMask { get; }
        public GameObject GOTarget { get; }
        public float MAXBranchLength { get; }
        public bool OnlySearch2D { get; }
    }
}