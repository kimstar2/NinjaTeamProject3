using UnityEngine;

namespace _Members.CJY.Scripts
{
    // 임시 보스 에셋 그리기 : AI 사용
    public static class BossTelegraph
    {
        private const int SortingOrder = 50;

        private static Sprite _boxSprite;
        private static Sprite _circleSprite;
        private static Material _lineMat;

        public static SpriteRenderer Box(Vector2 center, Vector2 size, float angle, Color color)
        {
            SpriteRenderer sr = Create("Telegraph_Box", BoxSprite, color);
            sr.transform.SetPositionAndRotation(center, Quaternion.Euler(0, 0, angle));
            sr.transform.localScale = new Vector3(size.x, size.y, 1f);
            return sr;
        }

        public static SpriteRenderer Circle(Vector2 center, float radius, Color color)
        {
            SpriteRenderer sr = Create("Telegraph_Circle", CircleSprite, color);
            sr.transform.position = center;
            sr.transform.localScale = new Vector3(radius * 2f, radius * 2f, 1f);
            return sr;
        }

        public static LineRenderer Line(Color color, float width)
        {
            var go = new GameObject("Telegraph_Line");
            var lr = go.AddComponent<LineRenderer>();
            if (_lineMat == null) _lineMat = new Material(Shader.Find("Sprites/Default"));
            lr.sharedMaterial = _lineMat;
            lr.positionCount = 2;
            lr.useWorldSpace = true;
            lr.startWidth = lr.endWidth = width;
            lr.startColor = lr.endColor = color;
            lr.sortingOrder = SortingOrder + 1;
            return lr;
        }

        private static SpriteRenderer Create(string name, Sprite sprite, Color color)
        {
            var go = new GameObject(name);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.color = color;
            sr.sortingOrder = SortingOrder;
            return sr;
        }

        // 1x1 사각형
        private static Sprite BoxSprite
        {
            get
            {
                if (_boxSprite == null)
                {
                    Texture2D tex = Texture2D.whiteTexture;
                    _boxSprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height),
                        new Vector2(0.5f, 0.5f), tex.width);
                }
                return _boxSprite;
            }
        }

        // 지름 1 원
        private static Sprite CircleSprite
        {
            get
            {
                if (_circleSprite == null)
                {
                    const int size = 64;
                    var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
                    float r = size * 0.5f;
                    for (int y = 0; y < size; y++)
                    for (int x = 0; x < size; x++)
                    {
                        float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(r, r));
                        tex.SetPixel(x, y, d <= r ? Color.white : Color.clear);
                    }
                    tex.Apply();
                    _circleSprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
                }
                return _circleSprite;
            }
        }
    }
}
