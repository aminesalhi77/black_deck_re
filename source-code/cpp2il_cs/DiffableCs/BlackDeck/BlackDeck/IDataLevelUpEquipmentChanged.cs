namespace BlackDeck;

public interface IDataLevelUpEquipmentChanged : IDataEventBase, IEventBase
{

	public bool IsSuccess
	{
		 get { } //Length: 0
	}

	[Nullable(1)]
	public IDataModelEquipment LevelUpEquipment
	{
		[NullableContext(1)]
		 get { } //Length: 0
	}

	public int Price
	{
		 get { } //Length: 0
	}

	public int StartLevel
	{
		 get { } //Length: 0
	}

	public bool get_IsSuccess() { }

	[NullableContext(1)]
	public IDataModelEquipment get_LevelUpEquipment() { }

	public int get_Price() { }

	public int get_StartLevel() { }

}

