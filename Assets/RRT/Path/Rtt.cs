using System;
using System.Collections.Generic;
using OctreePathFinder.stanford_bunny;
using UnityEngine;
using UnityEngine.Serialization;
using Tree = RRT.TreeNode.Tree;

namespace RRT.Path
{
    public class Rtt : MonoBehaviour
    {
        public MoverAround moverAround;
        private bool _setNewPath;
        
        public bool restartRtt;
        public bool displayTree;
        
        public GameObject targetNode;

        public Transform minPlaceTransform;
        public Transform maxPlaceTransform;

        public float maxStepLength = 5;
        public int maxIterations = 5000;
        public int maxNodesPerFixedUpdate = 20;
        
        public LayerMask obstacleMask;
        public bool onlySearch2DSpace;
        
        private Vector3 _min;
        private Vector3 _max;
        
        private int _counter;

        private RttBasic _rrtSearchStrategy;
        private Tree _tree;
        private void Start()
        {
            UpdateBounds();
            
            restartRtt = false;
            _setNewPath = false;
            _counter = 0;
            _tree = new Tree(transform.position);
            var rrtConfig = new RttConfig(_tree, _max, _min, obstacleMask, targetNode, maxStepLength,
                onlySearch2DSpace);
            
            _rrtSearchStrategy= new RttBasic(rrtConfig);
        }
        public void UpdateBounds()
        {
            _min = minPlaceTransform.position;
            _max = maxPlaceTransform.position;
        }

        private void FixedUpdate()
        {
            if (restartRtt) Start();
            
            if (_tree == null || _rrtSearchStrategy == null)
                return;

            if (_counter == maxIterations)
            {
                Debug.Log("Exceeded MaxIterations of " + maxIterations + " Stopped RRT Execution");
                return;
            }

            var i = 0;
            while (i < maxNodesPerFixedUpdate && _counter <= maxIterations && (!_tree.HasFoundPath))
            {
                var newNode = _rrtSearchStrategy.AddOneNodeToTree();
                if (newNode != null) 
                    _counter++;
                i++;
            }
            
            if (_tree.HasFoundPath && _setNewPath == false)
            {
                var node = _tree.TargetNode;
                var nextNode = node.parent;
                var positions = new List<Vector3>();
                
                while (nextNode != null)
                {
                    positions.Add(nextNode.Position);
                    Gizmos.color = Color.red;
                    node = nextNode;
                    nextNode = node.parent;
                }
                positions.Reverse();
                moverAround.SetPath(positions);
                _setNewPath = true;
                Debug.Log("Found Path");
            }
        }
        private void OnDrawGizmos()
        {
            if (_tree == null) return;

            if (displayTree)
            {
                var lines = _tree.rootNode.GetLinesToChildren();
                Gizmos.color = Color.blue;
                foreach (var (start, end) in lines) Gizmos.DrawLine(start, end);
                
                Vector3 min = Vector3.Min(_min, _max);
                Vector3 max = Vector3.Max(_min, _max);
                Vector3 center = (min + max) / 2;
                Vector3 size = max - min;
                Gizmos.color = Color.green;
                Gizmos.DrawWireCube(center, size);
            }
            
            if (!_tree.HasFoundPath) return;
            var node = _tree.TargetNode;
            var nextNode = node.parent;
            while (nextNode != null)
            {
                Gizmos.color = Color.red;
                Gizmos.DrawLine(node.Position, nextNode.Position);
                node = nextNode;
                nextNode = node.parent;
            }
        }
    }
}