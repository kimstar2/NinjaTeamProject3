using NaughtyAttributes;
using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace _Members.KDH.Scripts.Object
{
    public class LightObstacle : MonoBehaviour
    {
        private Light2D _lightObj;
        [SerializeField, Range(1, 4)] private float randomMaxIntensity = 1;
        [SerializeField] private bool isReverseDir;
        [SerializeField, MinMaxSlider(0f, 360f)] private Vector2 innerOuterRadius = new Vector2(180f, 360f);
        [SerializeField] private List<Color> colorList = new List<Color>();

        private void Awake()
        {
            _lightObj = GetComponentInChildren<Light2D>();
        }

        private void Start()
        {
            _lightObj.intensity = GetRangeIntensity();
            _lightObj.color = GetRangeColor();
            if (GetRandomIntZeroToOne() == 0)
            {
                _lightObj.pointLightInnerRadius = isReverseDir ? innerOuterRadius.x : innerOuterRadius.y;
            }
            else
            {
                _lightObj.pointLightInnerRadius = isReverseDir ? -innerOuterRadius.x : -innerOuterRadius.y;
            }
        }

        private Color GetRangeColor()
        {
            int index = Random.Range(0, colorList.Count);

            return colorList[index];
        }

        private float GetRangeIntensity()
        {
            return Random.Range(0, randomMaxIntensity);
        }

        private int GetRandomIntZeroToOne()
        {
            int value = Random.Range(0, 1);

            return value;
        }
    }
}