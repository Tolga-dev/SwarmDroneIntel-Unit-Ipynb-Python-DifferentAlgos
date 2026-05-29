using System;
using System.Linq;
using OcTreeLearning;
using OctreePath.Scripts;
using OctreePathFinder;
using UnityEngine;
using Random = UnityEngine.Random;

namespace OctreeLearning
{
    public class OcTreeGenerator : MonoBehaviour
    {
        public bool showEdge = true;
        public bool showPath= true;
        public bool showLeaves= true;

        [SerializeField] private int maxLevel = 3;
        public OcTree Tree;
        
        public readonly Vector3Int[] Directions = new[]
        {
            new Vector3Int(0, 0, 0),
            new Vector3Int(0, 0, 1),
            new Vector3Int(0, 1, 0),
            new Vector3Int(0, 1, 1),
            new Vector3Int(1, 0, 0),
            new Vector3Int(1, 0, 1),
            new Vector3Int(1, 1, 0),
            new Vector3Int(1, 1, 1)
        };
        
        private Bounds _initialBounds;
        public Transform startOcTreePoint;
        public Transform endOcTreePoint;
        private void InitializeBounds()
        {
            Vector3 min = Vector3.Min(startOcTreePoint.position, endOcTreePoint.position);
            Vector3 max = Vector3.Max(startOcTreePoint.position, endOcTreePoint.position);

            Vector3 center = (min + max) / 2f;
            Vector3 size = max - min;

            _initialBounds = new Bounds(center, size);
        }
        
        private void Update()
        {
            InitializeBounds();
            Tree = new OcTree(_initialBounds, maxLevel, this);
            Tree.Insert();  
        } 
        
        private void OnDrawGizmos()
        {
            void DrawOctree(OcTreeNode octree)
            {
                if (octree.IsLeaf )
                {
                    if (octree.Occupied == false )
                    {
                        Gizmos.color = Color.red;
                    }
                    else if (octree.IsLeaf == false)
                    {
                        Gizmos.color = Color.yellow;
                    }
                    else
                    {
                        return;
                    }
                }
                else if(octree.Occupied == false)
                {
                    Gizmos.color = Color.magenta;
                }
                else
                {
                    return;
                }

                var size = octree.Bounds.max - octree.Bounds.min;
                var center = octree.Bounds.min + size / 2;
                Gizmos.DrawWireCube(center, size);
            }

           
            if (Tree != null)
            {
                var allNodes = Tree.GetNodes().ToList();
                foreach (var node in allNodes)
                {
                    DrawOctree(node);
                }
            }
        }
        public OcTreeNode GetNotOccupiedRandomNode()
        {
            var nodes = Tree.GetNodes().ToList();
            nodes = nodes.Where(x => x.Occupied == false && x.IsLeaf).ToList();
            return nodes[Random.Range(0, nodes.Count)];
        }
    }
}