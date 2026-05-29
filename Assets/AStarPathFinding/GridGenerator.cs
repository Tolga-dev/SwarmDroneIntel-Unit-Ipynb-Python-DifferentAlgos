using System;
using Unity.VisualScripting;
using UnityEngine;

namespace AStarPathFinding
{
    public class GridGenerator : MonoBehaviour
    {
        public Grid Grid;
        public GameObject obstaclePrefab;
        public GameObject nodePrefab;
        public GameObject targetPrefab;
        
        public int width = 10;
        public int height = 10;
        public int obstacleAmount = 5;
        
        public bool generateObstacle = false;

        public Camera camera;
        public float cofactor;

        private void Start()
        {
            Grid = new Grid(this,nodePrefab, width, height, targetPrefab, generateObstacle, obstacleAmount, obstaclePrefab);
        }

        private void Update()
        {
            if(Input.GetMouseButtonDown(0))
                ToggleNodeFromMousePosition();
            if (Input.GetMouseButton(0) && Input.GetKeyDown(KeyCode.T))
                SetTargetFromMousePosition();
            if (Input.GetKeyDown(KeyCode.F))
                StartAStar();
        }

        private void StartAStar()
        {
            Grid.FindPath();
        }

        private void SetTargetFromMousePosition()
        {
            Grid.SetTargetToggle(GetMousePositionFromCast());
        }

        private void ToggleNodeFromMousePosition()
        {
            Grid.ToggleThePosition(GetMousePositionFromCast());
        }

        public Vector3 GetMousePositionFromCast()
        {
            var ray = camera.ScreenPointToRay(Input.mousePosition);

            if (Physics.Raycast(ray, out var hit))
            {
                return hit.transform.position;
            }                
            return default;
        }

        public void OnDrawGizmos()
        {
            Grid?.DrawGridConnections();
        }
    }
}