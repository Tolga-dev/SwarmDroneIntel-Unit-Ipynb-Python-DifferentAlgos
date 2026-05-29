using System;
using System.Collections.Generic;
using ArmyFormations.Scripts.Base;
using UnityEngine;

namespace ArmyFormations.Scripts.Formations
{
    public class BoxFormation : FormationState {
        public BoxFormation(ArmyManagerBase exampleArmy) : base(exampleArmy)
        {
        }
        public override IEnumerable<Vector3> EvaluatePoints() {
            var middleOffset = new Vector3(UnitWidth * 0.5f, 0, UnitDepth * 0.5f);

            for (var x = 0; x < UnitWidth; x++) {
                for (var z = 0; z < UnitDepth; z++) {
                    
                    if (CanRemoveMid(x,z)) continue;
                    
                    var pos = new Vector3(x + Offset(z), 0, z);
                    pos -= middleOffset;

                    pos += GetNoise(pos);
                    pos *= Spread;

                    yield return pos;
                }
            }
        }

        public float Offset(int z)
        {
            return (z % 2 == 0 ? 0 : NthOffset);
        }

        private bool CanRemoveMid(int x, int z)
        {
            return RemoveMid && x != 0 && x != UnitWidth - 1 && z != 0 && z != UnitDepth - 1;
        }
        
    }
}