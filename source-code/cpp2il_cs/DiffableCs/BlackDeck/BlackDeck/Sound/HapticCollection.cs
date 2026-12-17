namespace BlackDeck.Sound;

[CreateAssetMenu(fileName = "HapticCollection", menuName = "ScriptableObject/Haptics/HapticCollection")]
[Nullable(0)]
[NullableContext(1)]
public class HapticCollection : ScriptableObject
{
	public HapticConfig UnitClick; //Field offset: 0x18
	public HapticConfig UnitInfo; //Field offset: 0x20
	public HapticConfig StartMove; //Field offset: 0x28
	public HapticConfig EnemyLeaderDeath; //Field offset: 0x30
	public HapticConfig EnemyAttack; //Field offset: 0x38
	public HapticConfig FoilLevelUp; //Field offset: 0x40
	public HapticConfig GodLevelUp; //Field offset: 0x48
	public HapticConfig CardLevelCapUp; //Field offset: 0x50

	public HapticCollection() { }

}

