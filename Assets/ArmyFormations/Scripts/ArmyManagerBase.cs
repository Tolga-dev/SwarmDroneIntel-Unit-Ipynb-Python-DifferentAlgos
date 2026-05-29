using System.Linq;
using ArmyFormations.Scripts.Base;
using ArmyFormations.Scripts.Controllers;
using UnityEngine;

namespace ArmyFormations.Scripts
{
    public class ArmyManagerBase : MonoBehaviour
    {
        public float noise = 0;
        public float spread = 1;
        public int unitWidth = 5;
        public int unitDepth = 5;
        public bool removeMid = false;
        public float nthOffset = 0;
        public float unitSpeed = 2;
        
        public GameObject unitPrefab;
        
        public FormationStateController FormationStateController;
        public UnitControllers UnitControllers;
        public FormationType formationType;
        
        public void Awake()
        {
            FormationStateController = new FormationStateController(this);
            UnitControllers = new UnitControllers(this);

            FormationStateController.SetState(formationType);
        }

        public void Update() {
            SetFormation();
        }
        private void SetFormation() {
            UnitControllers.Points = CurrentState.EvaluatePoints().ToList();
            UnitControllers.UpdateUnit();
        }
        public FormationState CurrentState => FormationStateController.GetStateCurrentState();
    }
}