using _Members.KDH.Scripts.Map;
using UnityEngine;

namespace _Members.KDH.Scripts.Object
{
    public class ElevatorAll : MonoBehaviour
    {
        [SerializeField] private Elevator[] elevators;

        private ElevatorGenerator _elevatorGenerator;

        private void Start()
        {
            _elevatorGenerator = FindFirstObjectByType<ElevatorGenerator>();
        }

        public void ExtinctionAll(Elevator elevator)
        {
            foreach (var entity in elevators)
            {
                if (entity == elevator)
                {
                    continue;
                }

                if (_elevatorGenerator.Elevators != null && _elevatorGenerator != null)
                    Destroy(_elevatorGenerator.Elevators);
            }
        }
    }
}
