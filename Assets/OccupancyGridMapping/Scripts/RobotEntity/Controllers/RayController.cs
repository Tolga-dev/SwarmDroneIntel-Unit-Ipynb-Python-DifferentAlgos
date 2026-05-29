using OccupancyGridMapping.Scripts.Manager;
using UnityEngine;

namespace OccupancyGridMapping.Scripts.RobotEntity.Controllers
{
    public class RayController : ControllerBase
    {
        private GridGeneratorManager GridGeneratorManager => Robot.gridGeneratorManager;
        private int NumRays => Robot.numRays;
        private float MaxRange => Robot.maxRange;
        public RayController(Robot robot) : base(robot)
        {
        }
        public void SimulateSensor()
        {
            var robotTransform = Transform;
            var position = Transform.position;
            float angleIncrement = 360f / NumRays;
            
            for (int i = 0; i < NumRays; i++)
            {
                float angle = i * angleIncrement;   
                Vector3 direction = Quaternion.Euler(0, angle, 0) * robotTransform.forward;

                Ray ray = new Ray(position, direction);
                if (Physics.Raycast(ray, out var hit, MaxRange))
                {
                    Debug.DrawLine(position, hit.point, Color.green);
                    Vector3 end = hit.point;
                    GridGeneratorManager.Grid.MarkLine(position, end, false);
                    GridGeneratorManager.Grid.MarkHitPoint(end); 
                }
                else
                {
                    Vector3 end = position + direction * MaxRange;
                    GridGeneratorManager.Grid.MarkLine(position, end, false);
                    Debug.DrawLine(position, end, Color.red);
                }   
            }
        }
        
        private Transform Transform => Robot.transform;
    }
}