using UnityEngine;

namespace _Members.CJY.Scripts
{
    public class BossRenderer : MonoBehaviour
    {
        private Transform _parent;

        private void Awake()
        {
            _parent = transform.parent != null ? transform.parent : transform;
        }

        public void Flip(Vector2 flipDir)
        {
            Vector2 dir = flipDir;
            if(_parent.position.x > dir.x)
                _parent.rotation = Quaternion.Euler(0, 180, 0);
            else 
                _parent.rotation = Quaternion.Euler(0, 0, 0);
        }
    }
}