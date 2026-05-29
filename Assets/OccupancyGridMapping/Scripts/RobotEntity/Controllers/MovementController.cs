using UnityEngine;

namespace OccupancyGridMapping.Scripts.RobotEntity.Controllers
{
    public class MovementController : ControllerBase
    {
        private Vector3 _targetPosition = Vector3.zero;
        public MovementController(Robot robot) : base(robot)
        {
            
        }
        
        public void MoveToTargetPosition()
        {
            if(_targetPosition == Vector3.zero)
                return;
            Vector3 direction = (_targetPosition - Transform.position).normalized;
            float distance = Vector3.Distance(Transform.position, _targetPosition);
            if (distance > Robot.ignoreAmount)
            {
                Transform.position += direction * (Time.deltaTime * Robot.speed);
                Transform.rotation = Quaternion.LookRotation(direction);
            }
            else
            {
                _targetPosition = Vector3.zero;
            }
        }

        public void SetTargetOfPosition(Vector3 posVector3)
        {
            _targetPosition = posVector3;
        }

        private Transform Transform => Robot.transform;
    }
}