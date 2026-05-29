using System.Collections.Generic;
using ArmyFormations.Scripts;
using ArmyFormations.Scripts.Base;
using OccupancyGridMapping.Scripts.Manager;
using UnityEngine;

namespace OccupancyGridMapping.Scripts.RobotEntity.Formations
{
    public class CircleFormation
    {
        private readonly ArmyManager _armyManager;
        public CircleFormation(ArmyManager armyManager)
        {
            _armyManager = armyManager;
        }
        
        public List<Vector3> EvaluatePointsWithStartPoint(Vector3 startPosition)
        {
            List<Vector3> pList = new List<Vector3>();
            
            int twisterAmount = UnitWidth + UnitDepth; // add leader position too
            float rotationStep = 360f / twisterAmount;
            for (int i = 0; i < twisterAmount; i++)
            {
                float angleDeg = rotationStep * i;
                float angleRad = angleDeg * Mathf.Deg2Rad;

                float x = Mathf.Cos(angleRad) * Spread;
                float z = Mathf.Sin(angleRad) * Spread;
                pList.Add(startPosition + new Vector3(x, 0, z));
            }
            
            return pList;
        }
        

        public float Spread => _armyManager.spread;
        public int UnitDepth => _armyManager.unitDepth;
        public int UnitWidth => _armyManager.unitWidth;
    }
}