using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using OctreeLearning;
using OcTreeLearning;
using OctreePath.Scripts.TreeGraph;
using OctreePathFinder;
using Priority_Queue;
using UnityEngine;
using Vector3 = UnityEngine.Vector3;

namespace OctreePath.Scripts {
    public class Graph {
        private OcTreeGenerator _octreeGenerator;
        private AStarPathFinder _aStarPathFinder;
        private readonly OcTree _ocTree;

        private readonly HashSet<Edge> _edges = new();

        
        private readonly List<OcTreeNode> _emptyLeaves = new();
        public Graph(OcTreeGenerator octreeGenerator, AStarPathFinder aStarPathFinder)
        {
            _aStarPathFinder = aStarPathFinder;
            _octreeGenerator = octreeGenerator;
            _ocTree = _octreeGenerator.Tree;
            
            GetEmptyLeaves(_ocTree.Root);
            GetEdges();
        }
        public void FindAPath()
        {
            _aStarPathFinder.Path.Clear();
            
            _aStarPathFinder.startNode = _octreeGenerator.GetNotOccupiedRandomNode();
            _aStarPathFinder.endNode = _octreeGenerator.GetNotOccupiedRandomNode();
            
            _octreeGenerator.StartCoroutine(FindTargetPath());
        }
        
        private IEnumerator FindTargetPath()
        {
            var cameFrom = new Dictionary<OcTreeNode, OcTreeNode>();
            var costSoFar = new Dictionary<OcTreeNode, float>();
            
            var frontier = new SimplePriorityQueue<OcTreeNode>();

            frontier.Enqueue(_aStarPathFinder.startNode, 0);

            cameFrom.Add(_aStarPathFinder.startNode, _aStarPathFinder.startNode);
            costSoFar.Add(_aStarPathFinder.startNode, 0);
            
            var currentOcTreeNode = _aStarPathFinder.startNode;

            while (frontier.Count > 0)
            {
                currentOcTreeNode = frontier.Dequeue();

                if (currentOcTreeNode.Equals(_aStarPathFinder.endNode))
                    break;

                foreach (var nodeEdge in currentOcTreeNode.Edges)
                {
                    var next = nodeEdge.A.Equals(currentOcTreeNode) ? nodeEdge.B : nodeEdge.A;
                    
                    var newCost = costSoFar[currentOcTreeNode] + nodeEdge.EdgeWeight;
                    if (!costSoFar.ContainsKey(next) || newCost < costSoFar[next])
                    {
                        costSoFar[next] = newCost;
                        cameFrom[next] = currentOcTreeNode;
                        
                        float fCost = newCost + Heuristic(currentOcTreeNode, next);
                        frontier.Enqueue(next, fCost);
                    }
                }
            }

            while (currentOcTreeNode.Equals(_aStarPathFinder.startNode) == false)
            {
                _aStarPathFinder.Path.Add(currentOcTreeNode);
                currentOcTreeNode = cameFrom[currentOcTreeNode];
            }
            _aStarPathFinder.Path.Reverse();
            yield return null;
        }
        
        public float Heuristic(OcTreeNode a,OcTreeNode b)
        {
            return Mathf.Abs(a.Bounds.center.x - b.Bounds.center.x)
                   + Mathf.Abs(a.Bounds.center.y - b.Bounds.center.y);
        }
        
        void GetEdges() {
            foreach (OcTreeNode leaf in _emptyLeaves) {
                foreach (OcTreeNode otherLeaf in _emptyLeaves) {
                    if (leaf.Equals(otherLeaf)) continue;
                    
                    if (leaf.Bounds.Intersects(otherLeaf.Bounds)) {
                        AddEdge(leaf, otherLeaf);
                    }
                }
            }
        }
        
        void GetEmptyLeaves(OcTreeNode node) {
            if (node.IsLeaf && node.Occupied == false) {
                _emptyLeaves.Add(node);
                
                return; 
            }
            foreach (OcTreeNode child in node.childrens) {
                if (child == null) continue;
                GetEmptyLeaves(child);
            }
            
            for (int i = 0; i < node.childrens.Length; i++) {
                for (int j = i + 1; j < node.childrens.Length; j++) {
                    if (i == j) continue;
                    AddEdge(node.childrens[i], node.childrens[j]);
                    
                }
            }
        }
        public void AddEdge(OcTreeNode a, OcTreeNode b) {

            if (a == null || b == null) return;

            if (a.IsLeaf && a.Occupied == false &&
                b.IsLeaf && b.Occupied == false
               )
            {
                var edge = new Edge(a, b);
                if (_edges.Add(edge)) {
                    a.Edges.Add(edge);
                    b.Edges.Add(edge);
                }
            }
        }
        public void OnDrawGizmos()
        {
            Gizmos.color = Color.cyan;

            if (_octreeGenerator.showEdge)
            {
                foreach (Edge edge in _edges) {
                    Gizmos.DrawLine(edge.A.Bounds.center, edge.B.Bounds.center);
                }
            }

            if (_octreeGenerator.showLeaves)
            {
                Gizmos.color = Color.green;
                foreach (var leaf in _emptyLeaves) {
                    Gizmos.DrawWireSphere(leaf.Bounds.center, leaf.Bounds.size.magnitude * 0.1f);
                }
            }

            if (_octreeGenerator.showPath)
            {
                if (_aStarPathFinder.endNode != null && _aStarPathFinder.startNode != null)
                {
                    Gizmos.color = Color.black;
                    Gizmos.DrawWireCube(_aStarPathFinder.startNode.Bounds.center, _aStarPathFinder.startNode.Bounds.size);
                    Gizmos.DrawWireCube(_aStarPathFinder.endNode.Bounds.center, _aStarPathFinder.startNode.Bounds.size);
                }
                
                Gizmos.color = Color.yellow;
                foreach (var pathPoint in _aStarPathFinder.Path) {
                    Gizmos.DrawWireSphere(pathPoint.Bounds.center, pathPoint.Bounds.size.magnitude * 0.3f);
                }
            }
        }
    }
}