namespace BlackDeck;

public class BattlePassLootPopUpData : BaseLootPopUpData
{
	[CompilerGenerated]
	private readonly MissionType <MissionType>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly bool <IsBonus>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	private readonly int <LevelLock>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly bool <IsPassLocked>k__BackingField; //Field offset: 0x2C

	public bool IsBonus
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public bool IsPassLocked
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public int LevelLock
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public MissionType MissionType
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	[NullableContext(1)]
	public BattlePassLootPopUpData(IDataModelItem lootItem, string description, MissionType missionType, bool isBonus = false, bool isPassLocked = false, int levelLock = -1) { }

	[CompilerGenerated]
	public bool get_IsBonus() { }

	[CompilerGenerated]
	public bool get_IsPassLocked() { }

	[CompilerGenerated]
	public int get_LevelLock() { }

	[CompilerGenerated]
	public MissionType get_MissionType() { }

}

