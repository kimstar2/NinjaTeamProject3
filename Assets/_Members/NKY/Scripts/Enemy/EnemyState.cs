using Unity.Behavior;

namespace _Members.NKY.Scripts.Enemy
{
	[BlackboardEnum]
	public enum EnemyState
	{
		IDLE,
		CHASE,
		ATTACK,
		SKILL,
		HIT,
		DEAD
	}
}
