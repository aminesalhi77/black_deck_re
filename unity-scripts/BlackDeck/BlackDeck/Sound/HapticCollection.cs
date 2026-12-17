using UnityEngine;

namespace BlackDeck.Sound;

[CreateAssetMenu(fileName = "HapticCollection", menuName = "ScriptableObject/Haptics/HapticCollection")]
public class HapticCollection : ScriptableObject
{
	public HapticConfig UnitClick;

	public HapticConfig UnitInfo;

	public HapticConfig StartMove;

	public HapticConfig EnemyLeaderDeath;

	public HapticConfig EnemyAttack;

	public HapticConfig FoilLevelUp;

	public HapticConfig GodLevelUp;

	public HapticConfig CardLevelCapUp;
}
