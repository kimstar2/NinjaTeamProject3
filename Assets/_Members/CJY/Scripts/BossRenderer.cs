using System;
using UnityEngine;

namespace _Members.CJY.Scripts
{
    public enum BossAnim
    {
        ATTACK,
        PATTERN1,
        PATTERN2,
        PATTERN3,
        PATTERN4,
        DEAD
    }
    
    
    public class BossRenderer : MonoBehaviour
    {
        private static readonly int[] AnimHashes =
        {
            Animator.StringToHash("ATTACK"),
            Animator.StringToHash("PATTERN1"),
            Animator.StringToHash("PATTERN2"),
            Animator.StringToHash("PATTERN3"),
            Animator.StringToHash("PATTERN4"),
            Animator.StringToHash("DEAD")
        };
        
        private static readonly int IdleHash = Animator.StringToHash("IDLE");
        private static readonly int MoveHash = Animator.StringToHash("MOVE");
        
        [SerializeField] private float flipDeadZone = 0.3f;

        private Transform _parent;
        private Animator _animator;
        private bool _facingLeft;
        private bool _facingUp;

        public event Action OnBossHit;

        private void Awake()
        {
            _parent = transform.parent != null ? transform.parent : transform;
            _animator = GetComponent<Animator>();
        }

        public void Flip(Vector2 lookPos)
        {
            Vector2 diff = lookPos - (Vector2)_parent.position;

            bool faceLeft = Mathf.Abs(diff.x) < flipDeadZone ? _facingLeft : diff.x < 0f;
            bool faceUp = Mathf.Abs(diff.y) < flipDeadZone ? _facingUp : diff.y > 0f;
            if (faceLeft == _facingLeft && faceUp == _facingUp) return;

            _facingLeft = faceLeft;
            _facingUp = faceUp;
            _parent.rotation = Quaternion.Euler(faceUp ? 180f : 0f, faceLeft ? 180f : 0f, 0f);
        }

        public void PlayAnim(BossAnim anim)
        {
            int hash = AnimHashes[(int)anim];
            _animator.SetTrigger(hash);
        }

        public void StopAnim()
        {
            foreach (int hash in AnimHashes)
            {
                _animator.ResetTrigger(hash);
            }
            
            _animator.Play(IdleHash);
        }

        public void SetMove(float speed)
        {
            _animator.SetFloat(MoveHash, speed);
        }

        public void HitTiming()
        {
            OnBossHit?.Invoke();
        }
    }
}