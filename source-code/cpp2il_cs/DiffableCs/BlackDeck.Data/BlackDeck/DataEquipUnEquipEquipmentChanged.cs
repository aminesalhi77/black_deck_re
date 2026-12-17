namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public sealed class DataEquipUnEquipEquipmentChanged : IDataEquipUnEquipEquipmentChanged, IDataEventBase, IEventBase
{
	[CompilerGenerated]
	private IReadOnlyList<IDataModelEquipment> <EquipEquipmentID>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private IReadOnlyList<IDataModelEquipment> <UnEquipEquipmentID>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private string <CardId>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private bool <IsDestroy>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private bool <IsAll>k__BackingField; //Field offset: 0x29
	[CompilerGenerated]
	private EquipUnEquipEquipmentEventSource <Source>k__BackingField; //Field offset: 0x2C

	public override string CardId
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public override IReadOnlyList<IDataModelEquipment> EquipEquipmentID
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public override bool IsAll
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	public override bool IsDestroy
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	public override EquipUnEquipEquipmentEventSource Source
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public override IReadOnlyList<IDataModelEquipment> UnEquipEquipmentID
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public DataEquipUnEquipEquipmentChanged() { }

	[CompilerGenerated]
	public override string get_CardId() { }

	[CompilerGenerated]
	public override IReadOnlyList<IDataModelEquipment> get_EquipEquipmentID() { }

	[CompilerGenerated]
	public override bool get_IsAll() { }

	[CompilerGenerated]
	public override bool get_IsDestroy() { }

	[CompilerGenerated]
	public override EquipUnEquipEquipmentEventSource get_Source() { }

	[CompilerGenerated]
	public override IReadOnlyList<IDataModelEquipment> get_UnEquipEquipmentID() { }

	[CompilerGenerated]
	public void set_CardId(string value) { }

	[CompilerGenerated]
	public void set_EquipEquipmentID(IReadOnlyList<IDataModelEquipment> value) { }

	[CompilerGenerated]
	public void set_IsAll(bool value) { }

	[CompilerGenerated]
	public void set_IsDestroy(bool value) { }

	[CompilerGenerated]
	public void set_Source(EquipUnEquipEquipmentEventSource value) { }

	[CompilerGenerated]
	public void set_UnEquipEquipmentID(IReadOnlyList<IDataModelEquipment> value) { }

}

