using System.Collections.Generic;
using ArmyFormations.Scripts;
using ArmyFormations.Scripts.Base;
using OccupancyGridMapping.Scripts.Manager;
using UnityEngine;

namespace OccupancyGridMapping.Scripts.RobotEntity.Formations
{
    public class BoxFormation
    {
        private readonly ArmyManager _armyManager;
        public BoxFormation(ArmyManager armyManager)
        {
            _armyManager = armyManager;
        }
        
        public List<Vector3> EvaluatePointsWithStartPoint(Vector3 startPosition)
        {
            List<Vector3> pList = new List<Vector3>();
            for (int x = 0; x < UnitWidth; x++)
            {
                for (int z = 0; z < UnitDepth; z++)
                {
                    var newPos = startPosition + new Vector3(x * Spread, 0, z * Spread);
                    pList.Add(newPos);
                }
            }
            return pList;
        }

        public float Spread => _armyManager.spread;
        public int UnitDepth => _armyManager.unitDepth;
        public int UnitWidth => _armyManager.unitWidth;
    }
}