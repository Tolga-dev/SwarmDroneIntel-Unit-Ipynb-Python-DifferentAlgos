using System;
using System.Collections;
using System.Collections.Generic;
using Extensions;
using LSwarm.Scripts.AStarPath.Grid;
using LSwarm.Scripts.AStarPath.Path;
using LSwarm.Scripts.RVO.src;
using UnityEngine;
using UnityEngine.Assertions;
using UnityEngine.SceneManagement;
using Random = UnityEngine.Random;
using Vector2 = LSwarm.Scripts.RVO.src.Vector2;

namespace LSwarm.Scripts
{
    public class GameMainManager : SingletonBehaviour<GameMainManager>
    {
        private float stepInterval = 1f / 30f; // 30 FPS
        public Benchmark benchmark = new Benchmark();
        public GameObject agentPrefab;
        public List<BoxCollider> obstacles = new List<BoxCollider>();
        public float successThreshold = 0.1f; // distance within which agent is considered successful
            
        private Dictionary<int, GameAgent> m_agentMap = new Dictionary<int, GameAgent>();

        public Transform spawnTransformStart;
        public Transform spawnTransformEnd;

        public int agentAmount;
        
        public Vector3Int[] directions = {
            new Vector3Int( 1, 0,  0), // Right
            new Vector3Int(-1, 0,  0), // Left
            new Vector3Int( 0, 0,  1), // Up
            new Vector3Int( 0, 0, -1), // Down
        };

        public OccupancyGrid OccupancyGrid;
        public AStarPathFinder PathFinder;
        
        public float radius;
        public GameObject cellPrefab;
        public float cellSize;
        public float ignoreAmountOfNewPath;

        public List<Transform> targetTransforms = new List<Transform>();
        public List<Transform> spawnPoints = new List<Transform>();
        public List<GameAgent> agents = new List<GameAgent>();

        public SaveValues saveValues;
        private void Start()
        {
            saveValues.SaveBenchmarksToFiles("/home/xamblot/Desktop/madiff/logs/lswarm");
            if(saveValues.currentTotalAgents > saveValues.maxTotalAgents)
                return;
            
            OccupancyGrid = new OccupancyGrid(this);
            PathFinder = new AStarPathFinder(this);
            
            Simulator.Instance.SetTimeStep(0.25f);
            Simulator.Instance.setAgentDefaults(15.0f, 10, 5.0f, 5.0f, 2.0f, 2.0f, new Vector2(0.0f, 0.0f));
            Simulator.Instance.processObstacles();

            if (spawnPoints.Count == 0)
            {
                for (int i = 0; i < saveValues.currentTotalAgents; i++)
                {
                    CreateAgentRandom();
                }
            }
            else
            {
                for (int i = 0; i < saveValues.currentTotalAgents; i++)
                {
                    CreateAgentAt(spawnPoints[i].position);
                }
            }
            StartCoroutine(SimulationSteps());
        }
        
        private void CreateAgentRandom()
        {
            Vector3 spawnPosition = Vector3.Lerp(spawnTransformStart.position, spawnTransformEnd.position, Random.Range(0f, 1f));
            CreateAgentAt(spawnPosition);
        }

        private void CreateAgentAt(Vector3 position)
        {
            Vector2 spawnPosition2D = position.ToXZ();
            int sid = Simulator.Instance.addAgent(spawnPosition2D);

            GameObject go = LeanPool.Scripts.LeanPool.Spawn(agentPrefab, position, Quaternion.identity);
            GameAgent ga = go.GetComponent<GameAgent>();

            Assert.IsNotNull(ga);
            ga.id = sid;

            m_agentMap.Add(sid, ga);
            ga.targetTransform = targetTransforms[Random.Range(0, targetTransforms.Count)];
        }
        
        private IEnumerator SimulationSteps()
        {
            agents.AddRange(m_agentMap.Values);
            for (int i = 0; i < saveValues.numberOfSteps; i++)
            {
                float startTime = Time.realtimeSinceStartup;

                Simulator.Instance.doStep();
                CheckAllCollisions();
                ComputeAgentReward();                
                
                float stepTime = Time.realtimeSinceStartup - startTime;

                benchmark.cumulativeComputeTime += stepTime;
                benchmark.computeSteps++;
                
                benchmark.finalComputeTimeAverageTime = benchmark.cumulativeComputeTime / benchmark.computeSteps * 10;
               

                float waitTime = Mathf.Max(0, stepInterval - stepTime);
                yield return new WaitForSeconds(waitTime);
            }

            ComputeSuccessRate();

            saveValues.Benchmarks.Add(new Benchmark()
            {
                totalCollisions = benchmark.totalCollisions,
                totalReward = benchmark.totalReward,
                computeSteps = benchmark.computeSteps,
                finalComputeTimeAverageTime = benchmark.finalComputeTimeAverageTime,
                numberOfAgents = saveValues.currentTotalAgents,
                successRate = benchmark.successRate
            });
            
            Debug.Log($" compute time{benchmark.finalComputeTimeAverageTime:F6} seconds" +
                      $" collision {benchmark.totalCollisions} " +
                      $" reward {benchmark.totalReward / benchmark.computeSteps}" +
                      $" success rate {benchmark.successRate:F2}"
            );
            saveValues.currentTotalAgents++;
            
            yield return new WaitForSeconds(1);
            
            print("Restarting scene...");

            SceneManager.LoadScene(SceneManager.GetActiveScene().name, LoadSceneMode.Single);
        }
        
        private bool CheckCollision(GameAgent a, GameAgent b)
        {
            float dist = Vector3.Distance(a.transform.position, b.transform.position);
            return dist < 8;
        }

        private void CheckAllCollisions()
        {
            for (int i = 0; i < agents.Count; i++)
            {
                for (int j = i + 1; j < agents.Count; j++)
                {
                    if (CheckCollision(agents[i], agents[j]))
                    {
                        benchmark.totalCollisions++;
                        agents[i].reward -= 5;
                        agents[j].reward -= 5;
                    }

                }
            }
        }
        public void ComputeAgentReward()
        {
            float totalReward = 0f;
            foreach (var agent in agents)
            {
                float distanceToTarget = Vector3.Distance(agent.transform.position, agent.targetTransform.position);
                float reward = distanceToTarget / 10;
                agent.reward = reward;  
                totalReward += reward;
            }
            benchmark.totalReward += totalReward / agents.Count;
            
        }

        public float ComputeSuccessCount()
        {
            int successCount = 0;
            foreach (var agent in agents)
            {
                float distToTarget = Vector3.Distance(agent.transform.position, agent.targetTransform.position);
                if (distToTarget <= successThreshold)
                    successCount++;
            }
            return successCount;
        }
        public void ComputeSuccessRate()
        {
            int totalAgents = agents.Count;
            benchmark.successRate = ComputeSuccessCount() / totalAgents;
        }
    }
}