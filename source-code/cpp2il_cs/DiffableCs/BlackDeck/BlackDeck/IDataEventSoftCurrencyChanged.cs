namespace BlackDeck;

public interface IDataEventSoftCurrencyChanged : IDataEventBase, IEventBase
{

	public int Count
	{
		 get { } //Length: 0
	}

	public int NewValue
	{
		 get { } //Length: 0
	}

	[Nullable(1)]
	public string SoftCurrencyId
	{
		[NullableContext(1)]
		 get { } //Length: 0
	}

	public int get_Count() { }

	public int get_NewValue() { }

	[NullableContext(1)]
	public string get_SoftCurrencyId() { }

}

