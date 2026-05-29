using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

namespace LSwarm.Scripts.AStarPath.Grid
{
    public class Node
    {
        public Vector2Int GridPosition;
        public Vector3 WorldPosition;
        public readonly Renderer Visual;
        public readonly List<Node> Neighbors = new List<Node>();
        public bool IsOccupied;
        private readonly GameMainManager _gameMainManager;
        public Vector2 Grid2Position;

        public Node(GameMainManager gridGeneratorManager,Vector3 worldPosition, Vector2Int gridPosition, float cellSize)
        {
            _gameMainManager = gridGeneratorManager;
            var cell = Object.Instantiate(gridGeneratorManager.cellPrefab, worldPosition, Quaternion.identity);
            
            var size = new Vector3(cellSize, 0.0001f, cellSize);
            cell.transform.localScale = size;

            GridPosition = gridPosition;
            WorldPosition = worldPosition;
            Visual = cell.GetComponent<Renderer>();
            Visual.material.color = Color.gray;
            Grid2Position = new Vector2(GridPosition.x, GridPosition.y);
        }
 
        public void SetOccupied(bool isOccupied)
        {
            IsOccupied = isOccupied;
            Visual.material.color = Color.Lerp(Color.black,Color.white , isOccupied ? 1 : 0);
        }

        
    }
    
    
}