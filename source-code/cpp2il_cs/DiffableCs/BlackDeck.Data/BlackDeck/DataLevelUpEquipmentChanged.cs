namespace BlackDeck;

public class DataLevelUpEquipmentChanged : IDataLevelUpEquipmentChanged, IDataEventBase, IEventBase
{
	[CompilerGenerated]
	[Nullable(1)]
	private readonly IDataModelEquipment <LevelUpEquipment>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly bool <IsSuccess>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly int <Price>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private readonly int <StartLevel>k__BackingField; //Field offset: 0x20

	public override bool IsSuccess
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	[Nullable(1)]
	public override IDataModelEquipment LevelUpEquipment
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 8
	}

	public override int Price
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override int StartLevel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	[NullableContext(1)]
	public DataLevelUpEquipmentChanged(IDataModelEquipment levelUpEquipment, bool isSuccess, int price, int startLevel) { }

	[CompilerGenerated]
	public override bool get_IsSuccess() { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override IDataModelEquipment get_LevelUpEquipment() { }

	[CompilerGenerated]
	public override int get_Price() { }

	[CompilerGenerated]
	public override int get_StartLevel() { }

}

