using System.Collections.Generic;
using OccupancyGridMapping.Scripts.Extensions;
using OccupancyGridMapping.Scripts.Manager;
using UnityEngine;
using Object = UnityEngine.Object;

namespace OccupancyGridMapping.Scripts.Grid
{
    public class OccupancyGrid
    {
        private readonly GridGeneratorManager _gridGeneratorManager;
        
        public readonly int Width;
        public readonly int Height;
        public readonly Node[,] Grid;
        private readonly float _cellSize;

        public readonly List<Node> AgentPositionNodes = new List<Node>();
        public List<Node> OldAgentPositionNodes;
        public OccupancyGrid(GridGeneratorManager gridGeneratorManager)
        {
            _gridGeneratorManager = gridGeneratorManager;
            Width = gridGeneratorManager.width;
            Height = gridGeneratorManager.height;
            _cellSize = gridGeneratorManager.cellSize;
            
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
                Grid[x, y] = new Node(_gridGeneratorManager, worldPos, new Vector2Int(x,y),_cellSize);
            }
        }
        
        private void SetNeighbors()
        {
            for (int x = 0; x < Width; x++)
            {
                for (int y = 0; y < Height; y++)
                {
                    Node currentNode = Grid[x, y];
                    foreach (var dir in _gridGeneratorManager.directions)
                    {
                        int neighborX = x + dir.x;
                        int neighborY = y + dir.z;

                        if (neighborX >= 0 && neighborX < Width && neighborY >= 0 && neighborY < Height)
                        {
                            currentNode.Neighbors.Add(Grid[neighborX, neighborY]);
                        }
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
        public void MarkLine(Vector3 start, Vector3 end, bool occupied)
        {
            var path = BresenhamLine.DrawLineVector2(start, end, _cellSize);
            
            int ignoreAmount = IgnoreAmount();
            if (path.Count <= ignoreAmount) return;

            foreach (var point in path)
            {
                MarkCell(point, occupied);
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
            var robotRadius = _gridGeneratorManager.armyManager.leaderRobot.radius;
            var ignoreAmount = Mathf.CeilToInt(robotRadius / _cellSize);
            return ignoreAmount;
        }
        public void Draw()
        {
            var grid = _gridGeneratorManager.Grid;
            Gizmos.color = Color.magenta;

            for (int x = 0; x < grid.Width; x++)
            {
                for (int y = 0; y < grid.Height; y++)
                {
                    var node = grid.Grid[x, y];
                    if (node == null) continue;
                    Gizmos.DrawWireSphere(node.WorldPosition, _gridGeneratorManager.radius);
                }
            }
        }

        public void UpdateAgentNodes()
        {
            UpdateOldAgentNode();
            AddAgentNodesFromSize();
            UpdateNewAgentNode();
        }
        public void AddAgentNodesFromSize()
        {
            var agent = _gridGeneratorManager.armyManager.leaderRobot;
            float radius = agent.radius; 
            Vector3 center = agent.transform.position;

            int minX = Mathf.RoundToInt((center.x - radius) / _cellSize);
            int maxX = Mathf.RoundToInt((center.x + radius) / _cellSize);
            int minY = Mathf.RoundToInt((center.z - radius) / _cellSize);
            int maxY = Mathf.RoundToInt((center.z + radius) / _cellSize);

            for (int x = minX; x <= maxX; x++)
            {
                for (int y = minY; y <= maxY; y++)
                {
                    if (x < 0 || y < 0 || x >= Width || y >= Height) continue;

                    Node node = Grid[x, y];
                    Vector3 nodeWorldPos = node.WorldPosition;
                    Vector2 nodeXZ = new Vector2(nodeWorldPos.x, nodeWorldPos.z);
                    Vector2 centerXZ = new Vector2(center.x, center.z);

                    if (Vector2.Distance(centerXZ, nodeXZ) <= radius)
                    {
                        AgentPositionNodes.Add(node);
                    }
                }
            }
        }
        private void UpdateOldAgentNode()
        {
            OldAgentPositionNodes = AgentPositionNodes;

            foreach (var agentPositionNode in OldAgentPositionNodes)
            {
                agentPositionNode.SetAgentNode(false);
            }
            
            AgentPositionNodes.Clear();
        }
        private void UpdateNewAgentNode()
        {
            foreach (var agentPositionNode in AgentPositionNodes)
            {
                agentPositionNode.SetAgentNode(true);
            }
        }
    }
}