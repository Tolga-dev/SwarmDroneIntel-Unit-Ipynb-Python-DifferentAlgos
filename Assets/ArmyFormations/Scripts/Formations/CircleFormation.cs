using System;
using System.Collections.Generic;
using ArmyFormations.Scripts.Base;
using UnityEngine;

namespace ArmyFormations.Scripts.Formations
{
    public class CircleFormation : FormationState
    {
        public CircleFormation(ArmyManagerBase exampleArmy) : base(exampleArmy)
        {
        }
        public override IEnumerable<Vector3> EvaluatePoints()
        {
            int twisterAmount = UnitWidth + UnitDepth;
            float rotationStep = 360f / twisterAmount;
            
            for (int i = 0; i < twisterAmount; i++)
            {
                float angleDeg = rotationStep * i;
                float angleRad = angleDeg * Mathf.Deg2Rad;

                float x = Mathf.Cos(angleRad) * ExampleArmy.spread;
                float z = Mathf.Sin(angleRad) * ExampleArmy.spread;

                yield return new Vector3(x, 0, z);
            }
        }
    }
}