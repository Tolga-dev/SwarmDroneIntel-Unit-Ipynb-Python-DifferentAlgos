using System.Collections.Generic;
using UnityEngine;

namespace RRT.TreeNode
{
    public class Node
    {
        private List<Node> children = new List<Node>();
        public Node parent;

        private float distanceToParent;
        private int failureCount;
        public float cost;
        public Vector3 Position;
        
        public Node(Vector3 nodePos)
        {
            Position = nodePos;
        }

        public Node GetClosestNodeInChildren(Vector3 nodePos)
        {
            var closestSqrDistance = (Position - nodePos).sqrMagnitude;
            var closestNode = this;

            foreach (var child in children)
            {
                var tempNode = child.GetClosestNodeInChildren(nodePos);
                var tempSqrDistance = (tempNode.Position - nodePos).sqrMagnitude;
                if (tempSqrDistance < closestSqrDistance)
                {
                    closestSqrDistance = tempSqrDistance;
                    closestNode = tempNode;
                }
            }

            return closestNode;
        }
        public void AddChild(Node child)
        {
            children.Add(child);
            child.parent = this;
        }

        public void AddChildWithCost(Node child)
        {
            AddChild(child);
            child.distanceToParent = (Position - child.Position).magnitude;
            child.cost = cost + child.distanceToParent;
            child.UpdateCost();
        }
        private void UpdateCost()
        {
            foreach (var child in children)
            {
                child.cost = cost + child.distanceToParent;
                child.UpdateCost();
            }
        }

        public List<Node> GetNeighboursWithinRadius(Node newNode, float radius)
        {
            return GetNeighboursInRadiusSqr(newNode, radius * radius);
        }

        private List<Node> GetNeighboursInRadiusSqr(Node newNode, float radiusSqr)
        {
            var closeNeighbourNodes = new List<Node>();

            if ((Position - newNode.Position).sqrMagnitude < radiusSqr)
                closeNeighbourNodes.Add(this);

            foreach (var child in children)
                closeNeighbourNodes.AddRange(child.GetNeighboursInRadiusSqr(newNode, radiusSqr));
            return closeNeighbourNodes;
        }
        public void PruneNodes(Vector3 posStart, Vector3 posEnd, float minPathCost)
        {
            children.RemoveAll(c => (c.Position - posEnd).magnitude + (c.Position - posStart).magnitude > minPathCost);
            
            foreach (var child in children)
                child.PruneNodes(posStart, posEnd, minPathCost);
        }

        public void RemoveAllChildNodes()
        {
            children.Clear();
        }
        public bool RemoveChild(Node child)
        {
            return children.Remove(child);
        }
        
        public void IncrementFailureCount(int maxAllowedFailures)
        {
            failureCount++;
            if (failureCount <= maxAllowedFailures || parent == null) return;
            
            parent.children.Remove(this);
            parent.IncrementFailureCount(maxAllowedFailures);
        }
        public List<(Vector3, Vector3)> GetLinesToChildren()
        {
            var list = new List<(Vector3, Vector3)>();
            foreach (var child in children)
            {
                list.Add((Position, child.Position));
                list.AddRange(child.GetLinesToChildren());
            }

            return list;
        }

        public Vector3 GetDirection(Vector3 position)
        {
            return position - Position;
        }
    }
}