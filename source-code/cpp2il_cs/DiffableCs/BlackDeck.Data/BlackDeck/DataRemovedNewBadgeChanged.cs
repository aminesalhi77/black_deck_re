namespace BlackDeck;

public class DataRemovedNewBadgeChanged : IDataRemovedNewBadgeChanged, IDataEventBase, IEventBase
{
	[CompilerGenerated]
	[Nullable(1)]
	private IDataModelEquipment <EquipmentId>k__BackingField; //Field offset: 0x10

	[Nullable(1)]
	public override IDataModelEquipment EquipmentId
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 8
		[CompilerGenerated]
		[NullableContext(1)]
		 set { } //Length: 8
	}

	public DataRemovedNewBadgeChanged() { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override IDataModelEquipment get_EquipmentId() { }

	[CompilerGenerated]
	[NullableContext(1)]
	public void set_EquipmentId(IDataModelEquipment value) { }

}

