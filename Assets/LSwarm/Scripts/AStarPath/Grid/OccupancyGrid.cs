using UnityEngine;

namespace LSwarm.Scripts.AStarPath.Grid
{
    public class OccupancyGrid
    {
        private readonly GameMainManager _gameMainManager;
        
        public readonly int Width;
        public readonly int Height;
        public readonly Node[,] Grid;
        private readonly float _cellSize;
        public OccupancyGrid(GameMainManager gameMainManager)
        {
            _gameMainManager = gameMainManager;

            var startPos = gameMainManager.spawnTransformStart.position;
            var endPosition = gameMainManager.spawnTransformEnd.position;
            
            _cellSize = gameMainManager.cellSize;
            
            Width = Mathf.RoundToInt((Mathf.Abs(startPos.x - endPosition.x)) / _cellSize);
            Height = Mathf.RoundToInt(Mathf.Abs(startPos.z - endPosition.z) / _cellSize);

            Grid = new Node[Width, Height];
            
            InitializeMap();
        }
        
        private void InitializeMap()
        {
            CreateWorldObjects();
            SetNeighbors();
        }
        private void CreateWorldObjects()
        {
            for (int x = 0; x < Width; x++)
            for (int y = 0; y < Height; y++)
            {
                Vector3 worldPos = new Vector3(x * _cellSize, 0, y * _cellSize);
                Grid[x, y] = new Node(_gameMainManager, worldPos, new Vector2Int(x,y),_cellSize);
            }
        }
        
        private bool IsColliding(Vector3 worldPos)
        {
            foreach (var collider in _gameMainManager.obstacles)
            {
                if (collider.bounds.Contains(worldPos))
                    return true;
            }
            return false;
        }

        private void SetNeighbors()
        {
            for (int x = 0; x < Width; x++)
            {
                for (int y = 0; y < Height; y++)
                {
                    Node currentNode = Grid[x, y];
                    foreach (var dir in _gameMainManager.directions)
                    {
                        int neighborX = x + dir.x;
                        int neighborY = y + dir.z;

                        if (neighborX >= 0 && neighborX < Width && neighborY >= 0 && neighborY < Height)
                        {
                            currentNode.Neighbors.Add(Grid[neighborX, neighborY]);
                        }
                    }
                    
                    if (IsColliding(currentNode.WorldPosition))
                    {
                        MarkHitPoint(currentNode.WorldPosition);
                    }
                }
            }
        }
        
        public void MarkHitPoint(Vector3 end)
        {
            Node centerNode = GetNodeFromPosition(end);
            if (centerNode == null) return;

            int radius = IgnoreAmount(); 

            for (int dx = -radius; dx <= radius; dx++)
            {
                for (int dy = -radius; dy <= radius; dy++)
                {
                    int x = centerNode.GridPosition.x + dx;
                    int y = centerNode.GridPosition.y + dy;

                    if (x < 0 || y < 0 || x >= Width || y >= Height)
                        continue;

                    float dist = Mathf.Sqrt(dx * dx + dy * dy);
                    if (dist <= radius)
                    {
                        Node node = Grid[x, y];
                        MarkCell(node, true);
                    }
                }
            }
        }
        private Node MarkCell(Vector3 position, bool occupied)
        {
            Node node = GetNodeFromPosition(position);
            if (node == null) return null;
            return MarkCell(node, occupied);
        }
        
        private Node MarkCell(Node node, bool occupied)
        {
            node.SetOccupied(occupied);
            return node;
        }
        
        public Node GetNodeFromPosition(Vector3 neighborPos)
        {
            int x = Mathf.RoundToInt(neighborPos.x / _cellSize);
            int y = Mathf.RoundToInt(neighborPos.z / _cellSize);
            if (x < 0 || y < 0 || x >= Width || y >= Height) return null;
            return Grid[x, y];
        }
        private int IgnoreAmount()
        {
            var robotRadius = _gameMainManager.radius;
            var ignoreAmount = Mathf.CeilToInt(robotRadius / _cellSize);
            return ignoreAmount;
        }
    }
}