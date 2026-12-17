namespace BlackDeck.Data.V1192;

[Nullable(0)]
[NullableContext(1)]
public sealed class DataModelIndexEquipmentLevelUp
{
	[CompilerGenerated]
	private List<DataModelIndexEquipmentLevelUpLevel> <indexes>k__BackingField; //Field offset: 0x10

	[JsonProperty("i")]
	public private List<DataModelIndexEquipmentLevelUpLevel> indexes
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonConstructor]
	public DataModelIndexEquipmentLevelUp() { }

	public DataModelIndexEquipmentLevelUp(List<DataModelIndexEquipmentLevelUpLevel> indexes) { }

	[CompilerGenerated]
	public List<DataModelIndexEquipmentLevelUpLevel> get_indexes() { }

	[CompilerGenerated]
	private void set_indexes(List<DataModelIndexEquipmentLevelUpLevel> value) { }

}

