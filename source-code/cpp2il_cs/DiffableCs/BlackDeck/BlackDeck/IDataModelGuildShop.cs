namespace BlackDeck;

[NullableContext(1)]
public interface IDataModelGuildShop
{

	public bool IsAlert
	{
		 get { } //Length: 0
	}

	public IReadOnlyDictionary<String, Int32> Limits
	{
		 get { } //Length: 0
	}

	public IReadOnlyDictionary<String, Int64> TimerSlots
	{
		 get { } //Length: 0
	}

	public int TimerSlotsAlert
	{
		 get { } //Length: 0
	}

	public bool get_IsAlert() { }

	public IReadOnlyDictionary<String, Int32> get_Limits() { }

	public IReadOnlyDictionary<String, Int64> get_TimerSlots() { }

	public int get_TimerSlotsAlert() { }

}

