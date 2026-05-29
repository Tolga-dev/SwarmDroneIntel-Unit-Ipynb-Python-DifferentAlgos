using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace ArmyFormations.Scripts.Controllers
{
    public class UnitControllers
    {
        public readonly List<GameObject> SpawnedUnits = new List<GameObject>();
        public List<Vector3> Points = new List<Vector3>();
        private readonly ArmyManagerBase _exampleArmy;
        public UnitControllers(ArmyManagerBase exampleArmy)
        {
            _exampleArmy = exampleArmy;
        }

        public void UpdateUnit()
        {
            if (IsThereTooManyPoints()) {
                var remainingPoints = Points.Skip(SpawnedUnits.Count);
                Spawn(remainingPoints);
            }
            else if (IsThereLessPoints()) {
                Kill(SpawnedUnits.Count - Points.Count);
            }
            MoveToPoints();

        }
        public void MoveToPoints()
        {
            for (var i = 0; i < SpawnedUnits.Count; i++) {
                SpawnedUnits[i].transform.position = Vector3.MoveTowards(SpawnedUnits[i].transform.position, _exampleArmy.transform.position + Points[i], _exampleArmy.unitSpeed * Time.deltaTime);
            }
        }
        public bool IsThereLessPoints()
        {
            return Points.Count < SpawnedUnits.Count;
        }

        public bool IsThereTooManyPoints()
        {
            return Points.Count > SpawnedUnits.Count;
        }

        public void Spawn(IEnumerable<Vector3> points) {
            foreach (var pos in points)
            {
                var unit = Object.Instantiate(_exampleArmy.unitPrefab, _exampleArmy.transform.position + pos, Quaternion.identity);
                SpawnedUnits.Add(unit);
            }
        }

        public void Kill(int num) {
            for (var i = 0; i < num; i++) {
                var unit = SpawnedUnits.Last();
                SpawnedUnits.Remove(unit);
                Object.Destroy(unit.gameObject);
            }
        }
        
    }
}