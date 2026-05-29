using System;
using System.Collections;
using System.Collections.Generic;
using OccupancyGridMapping.Scripts.RobotEntity;
using OccupancyGridMapping.Scripts.RobotEntity.Formations;
using UnityEngine;

namespace OccupancyGridMapping.Scripts.Manager
{
    public class ArmyManager : MonoBehaviour
    {
        public GridGeneratorManager gridGeneratorManager;
        public CircleFormation CircleFormation;
        
        public float spread;
        public int unitDepth;
        public int unitWidth;
        
        public Robot leaderRobot;
        public List<FollowerRobot> followerRobots = new List<FollowerRobot>();
        public List<Vector3> formationPoints = new List<Vector3>();
        public void Starter()
        {
            CircleFormation = new CircleFormation(this);
        }
        private void Update()
        {
            formationPoints = CircleFormation.EvaluatePointsWithStartPoint(leaderRobot.transform.position);

            for (int i = 0; i < followerRobots.Count; i++)
            {
                var currentNode = gridGeneratorManager.Grid.GetNodeFromPosition(followerRobots[i].transform.position);
                var targetNode = gridGeneratorManager.Grid.GetNodeFromPosition(formationPoints[i]);
                
                var path = gridGeneratorManager.AStarPathFinder.FindTargetPath(currentNode, targetNode);
                followerRobots[i].SetTarget(path);
            }
        }
    }
}