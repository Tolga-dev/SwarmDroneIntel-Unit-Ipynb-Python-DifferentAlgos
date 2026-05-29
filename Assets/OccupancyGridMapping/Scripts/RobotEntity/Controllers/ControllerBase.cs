namespace OccupancyGridMapping.Scripts.RobotEntity.Controllers
{
    public class ControllerBase
    {
        public Robot Robot;
        public ControllerBase(Robot robot)
        {
            Robot = robot;
        }
    }
}