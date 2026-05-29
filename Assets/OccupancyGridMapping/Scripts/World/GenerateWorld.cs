using System.Collections.Generic;
using OccupancyGridMapping.Scripts.Manager;
using UnityEngine;

namespace OccupancyGridMapping.Scripts.World
{
    public class GenerateWorld
    {
        public GenerateWorld(GridGeneratorManager gridGeneratorManager, int width, int height, int obstacleAmount = 0)
        {
            List<Vector2Int> positions = new List<Vector2Int>();
            for (int x = 0; x < width; x++)
            for (int y = 0; y < height; y++)
                positions.Add(new Vector2Int(x, y));
            
            Shuffle(positions);

            HashSet<Vector2Int> obstaclePositions = new HashSet<Vector2Int>();
            for (int i = 0; i < Mathf.Min(obstacleAmount, positions.Count); i++)
                obstaclePositions.Add(positions[i]);

            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    
                    Vector2Int pos = new Vector2Int(x, y);
                    bool isObstacle = obstaclePositions.Contains(pos);

                    if(isObstacle == false) continue;
                    
                    GameObject prefab = gridGeneratorManager.obstaclePrefab;
                    var go = Object.Instantiate(prefab, new Vector3(x * Random.Range(1,2), 0, y * Random.Range(1,2)), Quaternion.identity);
                    go.GetComponent<Renderer>().material = gridGeneratorManager.obstacleMaterial;
                }
            }
        }
        private void Shuffle<T>(List<T> list)
        {
            for (int i = 0; i < list.Count; i++)
            {
                int randomIndex = Random.Range(i, list.Count);
                (list[i], list[randomIndex]) = (list[randomIndex], list[i]);
            }
        }
    }
}