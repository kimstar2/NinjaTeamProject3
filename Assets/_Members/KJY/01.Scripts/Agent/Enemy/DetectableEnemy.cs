using _Members.KJY._01.Scripts.Object.Detector;
using _Members.NKY.Scripts.Enemy;
using UnityEngine;

namespace _Members.KJY._01.Scripts.Agent.Enemy
{
    public class DetectableEnemy : AbstractEnemy
    {
        [field:SerializeField] public BaseOverlap TargetDetector {get; private set;}
    }
}