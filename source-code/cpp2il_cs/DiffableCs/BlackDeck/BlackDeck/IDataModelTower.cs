namespace BlackDeck;

[NullableContext(1)]
public interface IDataModelTower
{

	public bool IsActive
	{
		 get { } //Length: 0
	}

	public int LastProgress
	{
		 get { } //Length: 0
	}

	public int MaxFloor
	{
		 get { } //Length: 0
	}

	public int MaxProgress
	{
		 get { } //Length: 0
	}

	public IReadOnlyDictionary<String, Int32> PricesShiftIndex
	{
		 get { } //Length: 0
	}

	public bool WasShownOpenPopup
	{
		 get { } //Length: 0
	}

	public bool get_IsActive() { }

	public int get_LastProgress() { }

	public int get_MaxFloor() { }

	public int get_MaxProgress() { }

	public IReadOnlyDictionary<String, Int32> get_PricesShiftIndex() { }

	public bool get_WasShownOpenPopup() { }

}

