using UnityEngine;

namespace _Members.KDH.Scripts.Object
{
    public class ElevatorAll : MonoBehaviour
    {
        [SerializeField] private Elevator[] elevators;

        public void ExtinctionAll(Elevator elevator)
        {
            foreach (var entity in elevators)
            {
                if (entity == elevator)
                {
                    continue;
                }

                if (entity != null)
                    Destroy(entity.gameObject);
            }
        }
    }
}
