using System.Collections.Generic;
using OctreeLearning;
using UnityEngine;

namespace OcTreeLearning
{
    public class OcTree
    {
        public readonly OcTreeNode Root;
        private readonly int _maxLevel;
        private readonly Dictionary<(Vector3Int coords, int level), OcTreeNode> _nodes;
        private OcTreeGenerator _ocTreeGenerator;

        public OcTree(Bounds bounds, int maxLevel, OcTreeGenerator ocTreeGenerator)
        {
            _ocTreeGenerator = ocTreeGenerator;
            _maxLevel = maxLevel;
            _nodes = new Dictionary<(Vector3Int coords, int level), OcTreeNode>();
            Root = AddNode(Vector3Int.zero, 0, bounds.min, bounds.size);
        }
        public void Insert()
        {
            Insert(Root);
        }

        private void Insert(OcTreeNode occupantBounds)
        {
            if (IsColliding(occupantBounds.Bounds) == false)
                return;

            if (occupantBounds.Level == _maxLevel)
            {
                occupantBounds.Occupied = true;
                return;
            }

            if (occupantBounds.IsLeaf)
            {
                AddNodeLeafs(occupantBounds);
                occupantBounds.IsLeaf = false;
            }

            for (int i = 0; i < 8; i++)
                Insert(occupantBounds.childrens[i]);
        }

        private void AddNodeLeafs(OcTreeNode occupantBounds)
        {
            for (int i = 0; i < 8; i++)
                occupantBounds.childrens[i] = AddChildNode(occupantBounds,_ocTreeGenerator.Directions[i]);
        }
        private OcTreeNode AddChildNode(OcTreeNode occupantBounds, Vector3Int offset)
        {
            var posNode = occupantBounds.Position;
            var parentMin = occupantBounds.Bounds.min;
            var baseCoordsOfPosition = new Vector3Int(posNode.x * 2, posNode.y * 2, posNode.z * 2);
            
            var childSize = (occupantBounds.Bounds.max - occupantBounds.Bounds.min) / 2;
            var childMin = parentMin + new Vector3(offset.x * childSize.x, offset.y * childSize.y, offset.z * childSize.z);
            return AddNode(baseCoordsOfPosition + offset, occupantBounds.Level + 1, childMin, childSize);
        }
        private OcTreeNode AddNode(Vector3Int pos, int i, Vector3 boundsMin, Vector3 boundsSize)
        {
            var center = boundsMin + boundsSize/2;
            var node = new OcTreeNode(_ocTreeGenerator,pos, i, new Bounds(center, boundsSize));
            _nodes.Add((pos, i), node);
            return node;
        }

        private bool IsColliding(Bounds boundsToCheck)
        {
            Physics.queriesHitTriggers = true;

            Vector3 center = boundsToCheck.center;
            float radius = Mathf.Min(boundsToCheck.extents.x, boundsToCheck.extents.y, boundsToCheck.extents.z);

            var hits = Physics.OverlapSphere(center, radius, ~0, QueryTriggerInteraction.Collide);
            if(hits.Length == 0)
                return false;
            return true;
            
        }
        public IEnumerable<OcTreeNode> GetNodes() => _nodes.Values;
    }
}