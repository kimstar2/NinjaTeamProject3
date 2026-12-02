using System;
using _Members.KJY._01.Scripts.Agent.Combat;
using _Members.KJY._01.Scripts.Object.Detector;
using UnityEngine;

namespace _Members.JJW._01.Code
{
    public class BulletStorm : MonoBehaviour
    {
        [SerializeField] private BaseOverlap attackOverlap;
        [SerializeField] private GameObject bulletStormEffect;
        [SerializeField] private float damage;
        private float _duration = 0f;
        private float _damageDuration = 0f;
        

        private void Awake()
        {
            bulletStormEffect.SetActive(false);
        }

        public void OnBulletStorm()
        {
            Debug.Log("지옥불 난사");
            bulletStormEffect.SetActive(true);
            attackOverlap.Detect();

            //0.4초마다 반복 되게
            AttackBulletStorm();
            
        }

        public void OffBulletStorm()
        {
            bulletStormEffect.SetActive(false);
        }

        private void AttackBulletStorm()
        {
            for (int i = 0; i < attackOverlap.Count; i++)
            {
                if (attackOverlap.Result[i].TryGetComponent(out IDamageable damageable))
                    damageable.ApplyDamage(new DamageData(damage,Vector2.zero));
            }
        }

        private void Update()
        {
            if (bulletStormEffect.activeSelf)
            {
                _duration += Time.deltaTime;

                if (_duration >= 7f)
                {
                    OffBulletStorm();
                    _duration = 0f;
                }
            }
        }
    }
}
