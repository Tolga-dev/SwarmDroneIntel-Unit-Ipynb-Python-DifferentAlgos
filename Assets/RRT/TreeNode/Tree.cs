using System.Collections.Generic;
using UnityEngine;

namespace RRT.TreeNode
{
    public class Tree
    {
        public Node rootNode;
        private Node _targetNode;
        public bool HasFoundPath;
        public Node TargetNode
        {
            get => _targetNode;
            set
            {
                _targetNode = value;
                HasFoundPath = true;
            }
        }
        public void AddChildNodeToParentNode(Node parentNode, Node childNode)
        {
            parentNode.AddChild(childNode);
        }
        public Node GetClosestNode(Vector3 pos)
        {
            return rootNode.GetClosestNodeInChildren(pos);
        }
        public Tree(Vector3 startPos)
        {
            rootNode = new Node(startPos);
        }
        
    }
}