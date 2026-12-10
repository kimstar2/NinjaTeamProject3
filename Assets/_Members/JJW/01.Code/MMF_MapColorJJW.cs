using System;
using MoreMountains.Feedbacks;
using UnityEngine;

namespace _Members.JJW._01.Code
{
    [Serializable]
    [FeedbackPath("JJW/Map Color")]
    public class MMF_MapColorJJW : MMF_MaterialSetProperty
    {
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

            Material[] materials = target.materials;
            if (materialIndex < 0 || materialIndex >= materials.Length) return;

            Material material = materials[materialIndex];
            if (material != null && material.HasProperty(_propertyID))
                material.SetFloat(_propertyID, value);
        }
    }
}
