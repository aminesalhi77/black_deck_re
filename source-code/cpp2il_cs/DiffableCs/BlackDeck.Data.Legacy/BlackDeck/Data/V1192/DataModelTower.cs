namespace BlackDeck.Data.V1192;

[Nullable(0)]
[NullableContext(1)]
public sealed class DataModelTower
{
	[JsonProperty("a")]
	public bool IsActive; //Field offset: 0x10
	[JsonProperty("mp")]
	public int MaxProgress; //Field offset: 0x14
	[JsonProperty("lp")]
	public int LastProgress; //Field offset: 0x18
	[JsonProperty("mf")]
	public int MaxFloor; //Field offset: 0x1C
	[JsonProperty("rt")]
	public int CheckpointRewardTaken; //Field offset: 0x20
	[CompilerGenerated]
	private Dictionary<Int32, DataModelTowerLoot> <Loot>k__BackingField; //Field offset: 0x28

	[JsonProperty("lt")]
	public Dictionary<Int32, DataModelTowerLoot> Loot
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public DataModelTower() { }

	[CompilerGenerated]
	public Dictionary<Int32, DataModelTowerLoot> get_Loot() { }

	[CompilerGenerated]
	public void set_Loot(Dictionary<Int32, DataModelTowerLoot> value) { }

}

