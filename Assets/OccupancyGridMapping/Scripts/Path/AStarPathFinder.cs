using System.Collections.Generic;
using OccupancyGridMapping.Scripts.Grid;
using OccupancyGridMapping.Scripts.Manager;
using Priority_Queue;
using UnityEngine;

namespace OccupancyGridMapping.Scripts.Path
{
    public class AStarPathFinder
    {
        private readonly GridGeneratorManager _gridGeneratorManager;
        
        public AStarPathFinder(GridGeneratorManager gridGeneratorManager)
        {
            _gridGeneratorManager = gridGeneratorManager;
        }
 
        public List<Node> FindTargetPath(Node startNode, Node targetNode)
        {
            var cameFrom = new Dictionary<Node, Node>();
            var costSoFar = new Dictionary<Node, float>();
    
            var path = new List<Node>();
            var frontier = new SimplePriorityQueue<Node>();

            frontier.Enqueue(startNode, 0);

            cameFrom.Add(startNode, startNode);
            costSoFar.Add(startNode, 0);

            var currentNode = startNode;
            var distanceToNeighbor = 1;
            var boolPathFound = false;
            while (frontier.Count > 0)
            {
                currentNode = frontier.Dequeue();

                if (currentNode == targetNode)
                {
                    boolPathFound = true;
                    break;
                }

                foreach (var next in GetNeighborsWithWeight(currentNode, false))
                {
                    if(next== null) continue;
                    
                    var newCost = costSoFar[currentNode] + distanceToNeighbor;

                    if (!costSoFar.ContainsKey(next) || newCost < costSoFar[next])
                    {
                        costSoFar[next] = newCost;
                        cameFrom[next] = currentNode;
                        
                        float fCost = newCost + Heuristic(currentNode, next);
                        frontier.Enqueue(next, fCost);
                    }

                }
            }

            if (boolPathFound == false)
                return null;
            
            while (currentNode != startNode)
            {
                path.Add(currentNode);
                currentNode = cameFrom[currentNode];
            }
            path.Reverse();

            return path;
        }
        public float Heuristic(Node a,Node b)
        {
            return Mathf.Abs(a.WorldPosition.x - b.WorldPosition.x) + Mathf.Abs(a.WorldPosition.z - b.WorldPosition.z);
        }
        
        private List<Node> GetNeighborsWithWeight(Node node, bool getWithWeight = true)
        {
            if (node == null)
                return null;
            if (getWithWeight)
                return node.Neighbors;
            
            List<Node> neighbors = new List<Node>();

            foreach (var neighbor in node.Neighbors)
            {
                if (neighbor.IsOccupied)
                    continue;
                neighbors.Add(neighbor);
            }
            
            return neighbors;
        }


        public void DrawPath(List<Node> path)
        {
            if (path == null)
            {
                Debug.Log("No Path Found!");
                return;
            }
           
            Gizmos.color = Color.blue;
                
            foreach (var pathPoint in path)
            {
                Gizmos.DrawWireSphere(pathPoint.WorldPosition, _gridGeneratorManager.radius*5);
            }
        }

        public void DrawPathVector(List<Vector3> pathVector3)
        {
            if (pathVector3 == null) return;
           
            Gizmos.color = Color.cyan;
                
            foreach (var pathPoint in pathVector3)
            {
                Gizmos.DrawWireSphere(pathPoint, _gridGeneratorManager.radius*5);
            }
        }
    }
}