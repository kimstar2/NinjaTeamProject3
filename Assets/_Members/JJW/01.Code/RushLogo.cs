using UnityEngine;
using UnityEngine.UI;

namespace _Members.JJW._01.Code
{
    [RequireComponent(typeof(RawImage))]
    [DisallowMultipleComponent]
    public sealed class RushLogo : MonoBehaviour
    {
        private const int Columns = 8;
        private const int Rows = 9;
        private const int LastFrame = 70;
        private const int FramesPerSecond = 25;
        private RawImage _image;
        private double _started;
        private int _frame;

        private void Awake()
        {
            _image = GetComponent<RawImage>();
        }

        private void OnEnable()
        {
            _started = Time.unscaledTimeAsDouble;
            _frame = -1;
            UpdateFrame();
        }

        private void Update()
        {
            UpdateFrame();
        }

        private void UpdateFrame()
        {
            // 일시정지 중에도 원본 GIF의 40ms 간격과 왕복 순서를 유지한다.
            int step = (int)((Time.unscaledTimeAsDouble - _started) * FramesPerSecond) % (LastFrame * 2);
            int frame = LastFrame - Mathf.Abs(step - LastFrame);
            if (frame == _frame) return;

            _frame = frame;
            _image.uvRect = new Rect((frame % Columns) / (float)Columns,
                (Rows - 1 - frame / Columns) / (float)Rows, 1f / Columns, 1f / Rows);
        }
    }
}
