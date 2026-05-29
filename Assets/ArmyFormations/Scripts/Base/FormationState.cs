using System.Collections.Generic;
using UnityEngine;

namespace ArmyFormations.Scripts.Base
{
    public enum FormationType
    {
        BoxType,
        CircleType
    }
    
    public abstract class FormationState {
        public ArmyManagerBase ExampleArmy;
        
        public abstract IEnumerable<Vector3> EvaluatePoints();

        protected FormationState(ArmyManagerBase exampleArmy)
        {
            ExampleArmy = exampleArmy;
        }
        
        protected Vector3 GetNoise(Vector3 pos) {
            var currentNoise = Mathf.PerlinNoise(pos.x * Noise, pos.z * Noise);

            return new Vector3(currentNoise, 0, currentNoise);
        }

        protected float Spread => ExampleArmy.spread;
        public int UnitWidth => ExampleArmy.unitWidth;
        public int UnitDepth => ExampleArmy.unitDepth;
        public bool RemoveMid => ExampleArmy.removeMid;
        public float NthOffset => ExampleArmy.nthOffset;
        public float Noise => ExampleArmy.noise;
    }
}