using RRT.TreeNode;
using UnityEngine;
using Tree = RRT.TreeNode.Tree;

namespace RRT.Path
{
    public class RttBasic
    {
        protected readonly RttConfig Config;
        protected readonly Tree Tree;

        public RttBasic(RttConfig rrtConfig)
        {
            Config = rrtConfig;
            Tree = Config.Tree;
        }

        public Node AddOneNodeToTree()
        {
            return AddOneNodeToTreeAtPosition(GetRandomPosition());
        }

        protected Node AddOneNodeToTreeAtPosition(Vector3 position)
        {
            var closestNode = Tree.GetClosestNode(position);
            var direction = closestNode.GetDirection(position);

            if (direction == Vector3.zero) return null;

            var directionMagnitude = direction.magnitude;
            var lengthMultiplier = Config.MAXBranchLength < directionMagnitude
                ? Config.MAXBranchLength
                : directionMagnitude;
            var newNode = new Node(closestNode.Position + direction / directionMagnitude * lengthMultiplier);

            if (!IsNotCollidingWithObstacle(closestNode.Position, direction, lengthMultiplier)) return null;
            Tree.AddChildNodeToParentNode(closestNode, newNode);

            if (IsCollidingWithTarget(closestNode.Position, direction, lengthMultiplier))
                Tree.TargetNode = newNode;
            return newNode;
        }

        protected Vector3 GetRandomPosition()
        {
            return new Vector3(Random.Range(Config.SearchAreaMin.x, Config.SearchAreaMax.x),
                Random.Range(Config.SearchAreaMin.y, Config.SearchAreaMax.y),
                Config.OnlySearch2D
                    ? Config.Tree.rootNode.Position.z
                    : Random.Range(Config.SearchAreaMin.z, Config.SearchAreaMax.z));
        }

        protected bool IsNotCollidingWithObstacle(Vector3 posStart, Vector3 direction, float directionMagnitude)
        {
            var isColliding = Physics.Raycast(posStart, direction, out var hit, directionMagnitude,
                Config.ObstacleLayerMask);
            return !isColliding || hit.collider.gameObject.Equals(Config.GOTarget);
        }
        protected bool IsCollidingWithTarget(Vector3 posStart, Vector3 direction, float directionMagnitude)
        {
            var isColliding = Physics.Raycast(posStart, direction, out var hit, directionMagnitude);
            return isColliding && hit.collider.gameObject.Equals(Config.GOTarget);
        }
    }
}