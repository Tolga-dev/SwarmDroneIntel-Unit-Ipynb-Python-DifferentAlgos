using System;
using System.Collections.Generic;
using OccupancyGridMapping.Scripts.Grid;
using UnityEngine;

namespace OccupancyGridMapping.Scripts.RobotEntity
{
    public class FollowerRobot : Robot
    {
        private void OnDrawGizmos()
        {
            DrawPath(Path);
        }

        public void DrawPath(List<Node> path)
        {
            if (path == null) return;
           
            Gizmos.color = Color.blue;
                
            foreach (var pathPoint in path)
            {
                Gizmos.DrawWireSphere(pathPoint.WorldPosition, gridGeneratorManager.radius*5);
            }
        }
    }
}