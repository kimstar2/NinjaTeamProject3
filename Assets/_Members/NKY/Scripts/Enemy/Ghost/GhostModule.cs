using _TevLib.ModuleSystem;
using _TevLib.ServiceLocatorSystem;
using _TevLib.ServiceLocatorSystem.PoolService;
using UnityEngine;

namespace _Members.NKY.Scripts.Enemy.Ghost
{
    public class GhostModule : MonoModule
    {
        [SerializeField] private PoolItemSO ghostPool;

        public void SpawnGhost(EnemyDataSo data, SpriteRenderer source)
        {
            if (data == null || !data.CanStealSkill || source == null) return;

            var pool = ServiceLocator.GetService<IPoolingService>();
            if (pool.Pop(ghostPool) is Ghost ghost)
                ghost.SetData(data, source);
        }
    }
}