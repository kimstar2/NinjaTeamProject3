using System;
using _Members.KJY._01.Scripts.Agent.Combat;
using _TevLib.ModuleSystem;
using _TevLib.ServiceLocatorSystem;
using _TevLib.ServiceLocatorSystem.PoolService;
using UnityEngine;

namespace _Members.NKY.Scripts.Enemy.Ghost
{
    public class GhostModule : MonoModule
    {
        [SerializeField] private PoolItemSO ghostPool;
        private EnemyDataSo _enemyData;
        
        private HealthCompo healthCompo;

        public override void Init(ModuleOwner owner)
        {
            base.Init(owner);
            healthCompo = Owner.GetModule<HealthCompo>();
        }


        public void ChangeData(EnemyDataSo data)
        {
            if(!data.isElite) return;
            
            _enemyData = data;

            SpawnGhost();
        }

        private void SpawnGhost()
        {
            if(!ServiceLocator.GetService<IPoolingService>().Pop(ghostPool).GameObject.
                   TryGetComponent(out Ghost ghost))
                return;
            
            ghost.transform.position = transform.position;
            ghost.SetData(_enemyData);
        }
    }
}