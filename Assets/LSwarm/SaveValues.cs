using System.Collections.Generic;
using System.IO;
using LSwarm.Scripts;
using UnityEngine;

namespace LSwarm
{
    [CreateAssetMenu(fileName = "BenchmarkVal", menuName = "BenchmarkVal", order = 0)]
    public class SaveValues : ScriptableObject
    {
        public int currentTotalAgents = 2;
        public int maxTotalAgents = 10;
        public List<Benchmark> Benchmarks = new List<Benchmark>();
        public int numberOfSteps;
        
        public void SaveBenchmarksToFiles(string folderPath)
        {
            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            foreach (var benchmark in Benchmarks)
            {
                string filename = $"log_lswarm_{benchmark.numberOfAgents}.txt";
                string fullPath = Path.Combine(folderPath, filename);

                using (StreamWriter writer = new StreamWriter(fullPath))
                {
                    writer.WriteLine("=== Final Averages ===");
                    writer.WriteLine($"Number of agents: {benchmark.numberOfAgents}");
                    writer.WriteLine($"Avg Compute Time    : {benchmark.computeSteps}");
                    writer.WriteLine($"Avg Collision Rate  : {benchmark.totalCollisions}");
                    writer.WriteLine($"Avg Reward          : {benchmark.totalReward}");
                    writer.WriteLine($"Avg Success Rate    : {benchmark.successRate}");
                }
            }
            Debug.Log($"Saved {Benchmarks.Count} benchmark files to {folderPath}");
        }
    }
}