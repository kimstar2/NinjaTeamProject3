using UnityEngine;

namespace _Members.KDH.Scripts.Object
{
    public class ElevatorAll : MonoBehaviour
    {
        public void ExtinctionAll(Elevator selected)
        {
            if (selected == null || !selected.gameObject.scene.IsValid())
            {
                Debug.LogWarning("씬에 생성된 Elevator를 넘겨야 합니다.", this);
                return;
            }

            foreach (var entity in FindObjectsByType<Elevator>(FindObjectsSortMode.None))
            {
                if (entity != selected)
                    Destroy(entity.gameObject);
            }
        }
    }
}