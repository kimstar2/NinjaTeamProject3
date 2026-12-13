using NaughtyAttributes;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace _Members.KDH.Scripts.Object
{
    public class LightObstacle : MonoBehaviour
    {
        private Light2D _lightObj;
        [SerializeField, Range(1, 50)] private float randomMaxRange = 10;
        [SerializeField, Range(0, 10)] private float randomMaxIntensity = 1;
        [SerializeField, MinMaxSlider(0f, 360f)] private Vector2 innerOuterRadius = new Vector2(180f, 360f);
        [SerializeField] private List<Color> colorList = new List<Color>();

        private void Awake()
        {
            _lightObj = GetComponentInChildren<Light2D>();
        }

        private void Start()
        {
            _lightObj.intensity = GetRangeIntensity(randomMaxIntensity);
            _lightObj.pointLightInnerRadius = randomMaxRange / 2;
            _lightObj.pointLightOuterRadius = randomMaxRange;
            _lightObj.color = GetRangeColor();
            _lightObj.pointLightInnerAngle = innerOuterRadius.x;
            _lightObj.pointLightOuterAngle = innerOuterRadius.y;

            if (GetIsRound())
            {
                transform.rotation = Quaternion.identity;
            }
            else
            {
                transform.rotation = Quaternion.Euler(0, 0, 180);
            }
        }

        private Color GetRangeColor()
        {
            int index = Random.Range(0, colorList.Count);

            return colorList[index];
        }

        private float GetRangeIntensity(float value)
        {
            return Random.Range(0, value);
        }

        private bool GetIsRound()
        {
            int value = Random.Range(0, 2);

            return value == 0 ? true : false;
        }
    }
}