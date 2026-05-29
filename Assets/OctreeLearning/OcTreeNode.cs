using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using Edge = OctreePath.Scripts.TreeGraph.Edge;

namespace OctreeLearning
{
    public class OcTreeNode
    {
        private readonly OcTreeGenerator _ocTreeGenerator;

        public OcTreeNode[] childrens = new OcTreeNode[8];
        
        public Vector3Int Position { get; set; }
        public int Level { get; set; }
        public Bounds Bounds { get; private set; }
        public bool IsLeaf { get; set; } = true;
        public bool Occupied { get; set; }
        
        // graph
        private static int _nextId;
        public readonly int ID;
        public List<Edge> Edges = new();
        
        public OcTreeNode(OcTreeGenerator ocTreeGenerator, Vector3Int position, int level, Bounds bounds)
        {
            _ocTreeGenerator = ocTreeGenerator;
            Position = position;
            Level = level;
            Bounds = bounds;
            ID = _nextId++;
        }
        public bool Equals(OcTreeNode other)
        {
            return Position.Equals(other.Position) && Level == other.Level;
        }
        public override bool Equals(object obj)
        {
            if (ReferenceEquals(null, obj)) return false;
            if (ReferenceEquals(this, obj)) return true;
            if (obj.GetType() != this.GetType()) return false;
            if (obj is OcTreeNode other && ID == other.ID) return true;
            
            return Equals((OcTreeNode)obj);
        }
        public override int GetHashCode()
        {
            return HashCode.Combine(Position, Level);
        }
        public static bool operator ==(OcTreeNode left, OcTreeNode right)
        {
            return Equals(left, right);
        }
        public static bool operator !=(OcTreeNode left, OcTreeNode right)
        {
            return !Equals(left, right);
        }
    }

}