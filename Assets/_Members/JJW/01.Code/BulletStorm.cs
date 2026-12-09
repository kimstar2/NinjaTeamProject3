using _Members.KJY._01.Scripts.Agent.Combat;
using _Members.KJY._01.Scripts.Object.Detector;
using UnityEngine;

namespace _Members.JJW._01.Code
{
    public class BulletStorm : MonoBehaviour
    {
        private const float AttackInterval = 0.4f;
        private const float StormDuration = 7f;

        [SerializeField] private BaseOverlap attackOverlap;
        [SerializeField] private GameObject bulletStormEffect;
        [SerializeField] private float damage;

        private float _duration;
        private float _damageDuration;

        private void Awake()
        {
            bulletStormEffect.SetActive(false);
        }

        public void OnBulletStorm()
        {
            Debug.Log("지옥불 난사");

            _duration = 0f;
            _damageDuration = 0f;

            bulletStormEffect.SetActive(true);
            AttackBulletStorm();
        }

        public void OffBulletStorm()
        {
            bulletStormEffect.SetActive(false);
        }

        private void Update()
        {
            if (!bulletStormEffect.activeSelf)
                return;

            _duration += Time.deltaTime;

            if (_duration >= StormDuration)
            {
                OffBulletStorm();
                return;
            }

            _damageDuration += Time.deltaTime;

            if (_damageDuration >= AttackInterval)
            {
                _damageDuration %= AttackInterval;
                AttackBulletStorm();
            }
        }

        private void AttackBulletStorm()
        {
            attackOverlap.Detect();

            for (int i = 0; i < attackOverlap.Count; i++)
            {
                if (attackOverlap.Result[i].TryGetComponent(out IDamageable damageable))
                {
                    damageable.ApplyDamage(new DamageData(damage, Vector2.zero));
                    Debug.Log("F");
                }
            }
        }
    }
}