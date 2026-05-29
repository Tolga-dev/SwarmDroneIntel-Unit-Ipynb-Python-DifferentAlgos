using System;
using System.Collections.Generic;
using ArmyFormations.Scripts.Base;
using ArmyFormations.Scripts.Formations;
using UnityEngine;

namespace ArmyFormations.Scripts.Controllers
{
    public class FormationStateController
    {
        private readonly Dictionary<Enum, FormationState>_states = new Dictionary<Enum, FormationState>();

        private FormationState _currentMovementMovementState;

        public FormationStateController(ArmyManagerBase formationArmy)
        {
            _states[FormationType.BoxType] = new BoxFormation(formationArmy);
            _states[FormationType.CircleType] = new CircleFormation(formationArmy);
        }
        public void SetState(FormationType formationType)
        {
            if (_states.TryGetValue(formationType, out var newState))
            {
                _currentMovementMovementState = newState;
            }
            else
            {
                Debug.LogWarning($"State {formationType} not found in the dictionary.");
            }
        }
        public FormationState GetStateCurrentState() => _currentMovementMovementState;
    }
}
