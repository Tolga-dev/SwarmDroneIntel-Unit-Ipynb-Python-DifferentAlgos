using System.Collections.Generic;
using OccupancyGridMapping.Scripts.Grid;
using OccupancyGridMapping.Scripts.Manager;
using OccupancyGridMapping.Scripts.RobotEntity.Controllers;
using UnityEngine;
using UnityEngine.Serialization;

namespace OccupancyGridMapping.Scripts.RobotEntity
{
    public class Robot : MonoBehaviour
    {
        public GridGeneratorManager gridGeneratorManager;
        private MovementController _movementController;
        private RayController _rayController;
        
        public int numRays;
        public float maxRange;
        
        public float speed = 0.5f;
        
        public bool moveToTarget;
        protected List<Node> Path;
        public float radius;
        public float ignoreAmount = 0.01f;

        private void Awake()
        {
            _movementController = new MovementController(this);
            _rayController = new RayController(this);
            radius = transform.localScale.x;
        }
        private void Start()
        {
            SetTarget(gridGeneratorManager.target.position);
        }
        private void Update()
        {
            _rayController.SimulateSensor();
            if(moveToTarget==false) return;
            _movementController.MoveToTargetPosition();
        }
        
        public void SetTarget(List<Node> path)
        {
            if (path == null)
            {
                SetTarget(transform.position);
                return;
            }
            Path = path;

            if(Path.Count <= 1)
                return;
             
            SetTarget(Path[0].WorldPosition);
        }
        public void SetTarget(Vector3 target)
        {
            _movementController.SetTargetOfPosition(target);
        }
    }
}