using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Serialization;

namespace LSwarm.Scripts
{
    [Serializable]
    public class Benchmark 
    {
        public float numberOfAgents = 0;
        [FormerlySerializedAs("CumulativeComputeTime")] public float cumulativeComputeTime = 0f;
        [FormerlySerializedAs("ComputeSteps")] public float computeSteps = 0;
        [FormerlySerializedAs("FinalComputeTimeAverageTime")] public float finalComputeTimeAverageTime = 0f;
        
        [FormerlySerializedAs("TotalCollisions")] public float totalCollisions = 0;
        
        [FormerlySerializedAs("TotalReward")] public float totalReward = 0;
        
        [FormerlySerializedAs("SuccessRate")] public float successRate;
    }
}