using System;
using System.Collections;
using System.Collections.Generic;
using MoreMountains.Feedbacks;
using UnityEngine;

namespace _Members.JJW._01.Code
{
    [Serializable]
    [FeedbackPath("JJW/Map Color")]
    public class MMF_MapColorJJW : MMF_MaterialSetProperty
    {
        private SandevistanAbility _ability;
        private double _startTime;
        private readonly List<Material> _materials = new();
        private MaterialPropertyBlock _properties;

        internal void Follow(SandevistanAbility ability, float duration)
        {
            _ability = ability;
            _startTime = Time.timeAsDouble;
            Duration = duration;
        }

        internal void ClearBackdrop()
        {
            if (_ability == null) return;
            _ability = null;
            IsPlaying = false;
            SetFloat(0f);
        }

        protected override IEnumerator InterpolationSequence(float intensityMultiplier)
        {
            if (_ability == null)
            {
                yield return base.InterpolationSequence(intensityMultiplier);
                yield break;
            }

            double start = _startTime;
            IsPlaying = true;
            while (_ability != null && _ability.IsActive && _startTime == start)
            {
                float elapsed = (float)(Time.timeAsDouble - start);
                float fade = Mathf.Min(elapsed / 0.13f, (Duration - elapsed) / 0.12f);
                SetFloat(NewFloat * Mathf.SmoothStep(0.16f, 1f, fade));
                yield return null;
            }
            if (_startTime == start) ClearBackdrop();
        }

        protected override void SetFloat(float newFloat)
        {
            SetRendererFloat(TargetRenderer, MaterialID, newFloat);
            if (ExtraTargetRenderers == null) return;

            foreach (ExtraRendererData data in ExtraTargetRenderers)
            {
                if (data != null) SetRendererFloat(data.TargetRenderer, data.MaterialID, newFloat);
            }
        }

        private void SetRendererFloat(Renderer target, int materialIndex, float value)
        {
            if (target == null) return;

            target.GetSharedMaterials(_materials);
            if (materialIndex < 0 || materialIndex >= _materials.Count) return;

            Material material = _materials[materialIndex];
            if (material == null || !material.HasProperty(_propertyID)) return;

            _properties ??= new MaterialPropertyBlock();
            target.GetPropertyBlock(_properties, materialIndex);
            _properties.SetFloat(_propertyID, value);
            target.SetPropertyBlock(_properties, materialIndex);
        }
    }
}
