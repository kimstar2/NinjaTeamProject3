using System.Collections.Generic;
using _TevLib.ServiceLocatorSystem.PoolService;
using UnityEngine;

namespace _Members.JJW._01.Code
{
    // 콜라이더 없이 공용 사각형 하나에 판정선이나 조준 표시를 그린다.
    public sealed class SkillGuideJJW : MonoBehaviour, IPoolable
    {
        [field: SerializeField] public PoolItemSO Item { get; private set; }
        public GameObject GameObject => gameObject;

        private static readonly int Guide = Shader.PropertyToID("_Guide");
        private MeshRenderer _renderer;
        private MaterialPropertyBlock _block;

        private void Awake()
        {
            _renderer = GetComponent<MeshRenderer>();
            _block = new MaterialPropertyBlock();
        }

        public void ResetItem() { }

        internal void Show(Vector2 center, Vector2 halfSize, float degrees, Vector4 guide)
        {
            Vector3 scale = transform.parent.lossyScale;
            transform.SetPositionAndRotation(center, Quaternion.Euler(0f, 0f, degrees));
            transform.localScale = new Vector3(2f * halfSize.x / Mathf.Abs(scale.x),
                2f * halfSize.y / Mathf.Abs(scale.y), 1f);
            _block.SetVector(Guide, guide);
            _renderer.SetPropertyBlock(_block);
            // 락온은 적 위에, 범위와 파동은 적 아래에 그린다.
            int order = guide.x == 3f ? 23 : -1;
            if (_renderer.sortingOrder != order) _renderer.sortingOrder = order;
        }
    }

    [System.Serializable]
    internal sealed class SkillGuides
    {
        [SerializeField] private PoolItemSO item;
        private Pool _pool;
        private readonly List<SkillGuideJJW> _active = new();

        private void Draw(Transform owner, int index, Vector2 center, Vector2 halfSize, float angle, Vector4 guide)
        {
            if (item == null) return;
            _pool ??= new Pool(item.prefab.GetComponent<SkillGuideJJW>(), owner, item.count);
            if (index == _active.Count) _active.Add((SkillGuideJJW)_pool.Pop());
            _active[index].Show(center, halfSize, angle, guide);
        }

        public void Clear(int keep = 0)
        {
            for (int i = _active.Count - 1; i >= keep; i--)
            {
                if (_active[i] != null) _pool.Push(_active[i]);
                _active.RemoveAt(i);
            }
        }

        public void Storm(Transform owner, Vector2 center, float radius, float beat, float opacity)
        {
            Draw(owner, 0, center, Vector2.one * (radius + 0.35f), 0f, new Vector4(0, beat, opacity, radius));
        }

        public void Wave(Transform owner, Vector2 center, float radius, float front, float opacity)
        {
            Draw(owner, 0, center, Vector2.one * (front + 0.65f), 0f,
                new Vector4(4, front / radius, opacity, front));
        }

        public void Nova(Transform owner, Vector2 center, float radius, float charge)
        {
            Draw(owner, 0, center, Vector2.one * (radius + 0.35f), 0f, new Vector4(1, charge, 1f, radius));
        }

        public void Aim(Transform owner, Vector2 direction, float spread, float charge)
        {
            if (direction.sqrMagnitude < 0.0001f)
            {
                Clear();
                return;
            }

            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            int count = spread < 1f ? 1 : 3;
            for (int i = 0; i < count; i++)
            {
                float degrees = angle + (i == 0 ? 0f : i == 1 ? -spread : spread);
                Vector3 axis = Quaternion.Euler(0f, 0f, degrees) * Vector3.right;
                Draw(owner, i, owner.position + axis * 4f, new Vector2(2.9f, 0.38f), degrees,
                    new Vector4(2, charge, 1f, 0));
            }
            Clear(count);
        }

        public void Lock(Transform owner, MissileTarget[] targets, float progress)
        {
            float margin = Mathf.SmoothStep(0.26f, 0.065f, progress * 4f);
            float alpha = 1f - Mathf.SmoothStep(0, 1, (progress - 0.7f) / 0.3f);
            int count = 0;
            foreach (var target in targets)
            {
                if (!target.IsAlive) continue;
                // 셰이더에서 모서리 선의 중심은 사각형 반폭의 80%에 있다.
                Vector2 size = (Vector2.Max(target.Extents, Vector2.one * 0.35f) + Vector2.one * margin) / 0.8f;
                Draw(owner, count++, target.Center, size, 0f, new Vector4(3, progress, alpha, 0));
            }
            Clear(count);
        }
    }
}
