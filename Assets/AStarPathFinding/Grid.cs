using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Priority_Queue;
using Unity.VisualScripting;
using UnityEngine;
using Object = UnityEngine.Object;
using Random = UnityEngine.Random;

namespace AStarPathFinding
{
    public class GridNode
    {
        public Vector3 position;
        public GameObject gameObject;
        public bool isInteractable;

        public int id;
        
        public List<GridNode> neighbours = new List<GridNode>();

        public Renderer cubeRenderer;
    }

    public class Grid
    {
        private GridGenerator _gridGenerator;
        public List<GridNode> Nodes = new List<GridNode>();

        private GameObject _obstaclePrefab;
        private GameObject _nodePrefab;
        private GameObject _targetPrefab;

        private GridNode _currentTarget;
        
        private readonly Vector3[] _directions = {
            new Vector3( 1, 0,  0), // Right
            new Vector3(-1, 0,  0), // Left
            new Vector3( 0, 0,  1), // Up
            new Vector3( 0, 0, -1), // Down
            new Vector3( 1, 0,  1), // Top-right (diagonal)
            new Vector3(-1, 0,  1), // Top-left (diagonal)
            new Vector3( 1, 0, -1), // Bottom-right (diagonal)
            new Vector3(-1, 0, -1)  // Bottom-left (diagonal)
        };
        
        public Grid(GridGenerator gridGenerator,GameObject prefab, int width, int height, GameObject targetPrefab, bool generateObstacle = false, int obstacleAmount = 0, GameObject prefabObstacle = null)
        {
            _gridGenerator = gridGenerator;
            _obstaclePrefab = prefabObstacle;
            _nodePrefab = prefab;
            _targetPrefab = targetPrefab;
            _currentTarget = null;
            
            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    var node = new GridNode
                    {
                        position = new Vector3(x, 0, y),
                        isInteractable = true,
                        gameObject = Object.Instantiate(_nodePrefab, new Vector3(x, 0, y), Quaternion.identity),
                        id = x+ y
                    };
                    node.cubeRenderer = node.gameObject.GetComponent<Renderer>();
                    
                    Nodes.Add(node);
                }
            }
            
            if (generateObstacle)
            {
                for (int i = 0; i < obstacleAmount; i++)
                {
                    var randomIndex = Random.Range(0, Nodes.Count);
                    UpdateNodeToObstacle(Nodes[randomIndex].position);
                }
            }
            
            foreach (var node in Nodes)
            {
                node.neighbours = GetNeighbors(node);
            }

            UpdateNodeToInteractable(Nodes[^1].position, _nodePrefab);
            _currentTarget = Nodes[^1];
            UpdateNodeToInteractable(_currentTarget.position, _targetPrefab);
        }
        
        private List<GridNode> GetNeighbors(GridNode node)
        {
            List<GridNode> neighbors = new List<GridNode>();
            
            foreach (Vector3 dir in _directions)
            {
                Vector3 neighborPos = node.position + dir;
                GridNode neighbor = GetNode(neighborPos);
                
                if (neighbor is { isInteractable: true })
                {
                    neighbors.Add(neighbor);
                }
            }

            return neighbors;
        }

        
        public GridNode GetNode(Vector3 position)
        {
            return Nodes.Find(node => node.position == position);
        }
        
        public void UpdateNodeToObstacle(Vector3 position)
        {
            var node = GetNode(position);
            if (node != null)
            {
                node.isInteractable = false;
                
                Object.Destroy(node.gameObject);
                node.gameObject = Object.Instantiate(_obstaclePrefab, node.position, Quaternion.identity);
                node.cubeRenderer = node.gameObject.GetComponent<Renderer>();
                
                foreach (var neighbor in node.neighbours)
                {
                    neighbor.neighbours.Remove(node);
                }
                node.neighbours.Clear();
            }
        }
        
        public void UpdateNodeToInteractable(Vector3 position, GameObject prefab)
        {
            var node = GetNode(position);
            if (node != null)
            {
                node.isInteractable = true;

                Object.Destroy(node.gameObject);
                node.gameObject = Object.Instantiate(prefab, node.position, Quaternion.identity);
                node.cubeRenderer = node.gameObject.GetComponent<Renderer>();

                node.neighbours = GetNeighbors(node);
                foreach (var neighbor in node.neighbours)
                {
                    neighbor.neighbours.Add(node);
                }
            }
        }

        public void ToggleThePosition(Vector3 clickPosition)
        {
            if (clickPosition == default)
                return;
            
            var node = GetNode(clickPosition);
            if (node == null) return;

            if (node.isInteractable)
                UpdateNodeToObstacle(clickPosition);
            else
                UpdateNodeToInteractable(clickPosition, _nodePrefab);
        }

        public void SetTargetToggle(Vector3 getMousePositionFromCast)
        {
            if (getMousePositionFromCast == default)
                return;
            
            var node = GetNode(getMousePositionFromCast);
            if (node == null) return;

            if (node.isInteractable)
            {
                _currentTarget = null;
                UpdateNodeToInteractable(getMousePositionFromCast, _nodePrefab);
            }
            else
            {
                UpdateNodeToInteractable(getMousePositionFromCast, _targetPrefab);
                _currentTarget = GetNode(getMousePositionFromCast);
            }

        }
        public float Heuristic(GridNode a,GridNode b)
        {
            return Mathf.Abs(a.position.x - b.position.x) + Mathf.Abs(a.position.y - b.position.y);
        }
        
        public void FindPath()
        {
            Debug.Log("Starting " + Nodes[0].position + " " + _currentTarget.position);
            _gridGenerator.StartCoroutine(FindTargetPath(Nodes[0], _currentTarget));
        }

        private IEnumerator FindTargetPath(GridNode startNode, GridNode targetNode)
        {
            var cameFrom = new Dictionary<GridNode, GridNode>();
            var costSoFar = new Dictionary<GridNode, float>();

            var path = new List<GridNode>();
            var frontier = new SimplePriorityQueue<GridNode>();

            frontier.Enqueue(startNode, 0);

            cameFrom.Add(startNode, startNode);
            costSoFar.Add(startNode, 0);

            var currentNode = startNode;
            var distanceToNeighbor = 1;

            while (frontier.Count > 0)
            {
                currentNode = frontier.Dequeue();

                if (currentNode == targetNode)
                    break;

                foreach (var next in currentNode.neighbours)
                {
                    next.cubeRenderer.material.color = Color.blue;
                    var newCost = costSoFar[currentNode] + distanceToNeighbor;

                    if (!costSoFar.ContainsKey(next) || newCost < costSoFar[next])
                    {
                        costSoFar[next] = newCost;
                        cameFrom[next] = currentNode;
                        
                        float fCost = newCost + Heuristic(currentNode, next);
                        frontier.Enqueue(next, fCost);
                    }

                }
                
                yield return new WaitForSeconds(0.01f);
            }

            while (currentNode != startNode)
            {
                path.Add(currentNode);
                currentNode = cameFrom[currentNode];
            }
            path.Reverse();

            foreach (var gridNode in path)
            {
                gridNode.cubeRenderer.material.color = Color.white;
                yield return new WaitForSeconds(0.01f);
            }
            
            yield return null;
        }

        public void DrawGridConnections()
        {
            if(Nodes == null || Nodes.Count == 0)
                return;

            var upperOffset = Vector3.up * _gridGenerator.cofactor;
            foreach (var node in Nodes)
            {
                if(!node.isInteractable) continue;

                foreach (var neighbor in node.neighbours)
                {
                    Debug.DrawLine(node.position+upperOffset, neighbor.position+upperOffset, Color.green, 0.1f);
                }
            }
        } 

    }
}