using System;
using System.Collections.Generic;
using OccupancyGridMapping.Scripts.Manager;
using UnityEngine;
using Object = UnityEngine.Object;

namespace OccupancyGridMapping.Scripts.Grid
{
    public class Node
    {
        public Vector2Int GridPosition;
        public Vector3 WorldPosition;
        public float NodeOccupiedValue; // 0.0 = free, 1.0 = occupied
        public readonly Renderer Visual;
        public readonly List<Node> Neighbors = new List<Node>();
        public bool IsAgentOnNode;
        public bool IsOccupied => NodeOccupiedValue < 0f;
        private readonly GridGeneratorManager _gridGeneratorManager;
        public Node(GridGeneratorManager gridGeneratorManager,Vector3 worldPosition, Vector2Int gridPosition, float cellSize)
        {
            _gridGeneratorManager = gridGeneratorManager;
            var cell = Object.Instantiate(gridGeneratorManager.cellPrefab, worldPosition, Quaternion.identity);
            
            var size = new Vector3(cellSize, 0.0001f, cellSize);
            cell.transform.localScale = size;

            GridPosition = gridPosition;
            WorldPosition = worldPosition;
            NodeOccupiedValue = 0;  
            Visual = cell.GetComponent<Renderer>();
            Visual.enabled = false;
            Visual.material.color = Color.gray;
        }
 
        public void SetOccupied(bool isOccupied)
        {
            NodeOccupiedValue += isOccupied ? -1 : 0.05f;
            NodeOccupiedValue = Math.Clamp(NodeOccupiedValue, -_gridGeneratorManager.maxMinPoint,
                _gridGeneratorManager.maxMinPoint);
            Visual.enabled = true;
            Visual.material.color = Color.Lerp(Color.black,Color.white, NodeOccupiedValue);
        }

        public void SetAgentNode(bool isAgentOnNode)
        {
            Visual.enabled = isAgentOnNode;
            Visual.material.color = isAgentOnNode ? Color.yellow : Color.white;
            IsAgentOnNode = isAgentOnNode;
        }
    }
    
    
}