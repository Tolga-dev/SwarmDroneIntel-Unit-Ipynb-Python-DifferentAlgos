using System.Collections.Generic;
using OccupancyGridMapping.Scripts.Extensions;
using OccupancyGridMapping.Scripts.Grid;
using OccupancyGridMapping.Scripts.Path;
using OccupancyGridMapping.Scripts.RobotEntity;
using OccupancyGridMapping.Scripts.World;
using UnityEngine;
using UnityEngine.Serialization;

namespace OccupancyGridMapping.Scripts.Manager
{
    public class GridGeneratorManager : MonoBehaviour
    {
        public ArmyManager armyManager;        
        public OccupancyGrid Grid;
        public AStarPathFinder AStarPathFinder; 

        public Material obstacleMaterial;
        public GameObject obstaclePrefab;
        
        // public int mapWidth = 10;
        // public int mapHeight = 10;
        // public int obstacleAmount = 5;
        
        public int width = 10;
        public int height = 10;
        
        public float cellSize;
        public GameObject cellPrefab;
        private List<Node> _path;

        public float radius;
        public float maxMinPoint = -10;
        public float minSealedPoint = -7;
        
        public Transform target;
        public Node CurrentNode;
        public Node TargetNode;
        private void Start()
        {
            // var generateWorld = new GenerateWorld(this,mapWidth, mapHeight, obstacleAmount);
            Grid = new OccupancyGrid(this);
            AStarPathFinder = new AStarPathFinder(this);
            armyManager.Starter();
        }

        private void Update()
        {
            CurrentNode = Grid.GetNodeFromPosition(LeaderRobot.transform.position);
            TargetNode = Grid.GetNodeFromPosition(target.position);
            
            _path = AStarPathFinder.FindTargetPath(CurrentNode, TargetNode);
            LeaderRobot.SetTarget(_path);
            // Grid.UpdateAgentNodes();
        }
        
        public void OnDrawGizmos()
        {
            DrawTargetCurrentNode();
            AStarPathFinder?.DrawPath(_path);
            Grid?.Draw();
        }

        private void DrawTargetCurrentNode()
        {
            if(TargetNode == null || CurrentNode == null) return;
            
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(TargetNode.WorldPosition, radius * 10);
            Gizmos.DrawWireSphere(CurrentNode.WorldPosition, radius * 10);
        }

        private Robot LeaderRobot => armyManager.leaderRobot;
        public Vector3Int[] directions = {
            new Vector3Int( 1, 0,  0), // Right
            new Vector3Int(-1, 0,  0), // Left
            new Vector3Int( 0, 0,  1), // Up
            new Vector3Int( 0, 0, -1), // Down
        };


    }
}