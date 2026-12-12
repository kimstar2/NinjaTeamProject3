using System.Threading;
using _Members.KJY._01.Scripts.Agent;
using _Members.KJY._01.Scripts.Agent.Combat.Weapon;
using Cysharp.Threading.Tasks;

namespace _Members.NKY.Scripts.Interface
{
    public interface IAsyncWeapon
    {
        CancellationTokenSource Cts { get; }

        UniTask AsyncAttack(AttackData data, IVelocityAddable velocityAdder);
        
        void CancelToken();
    }
}