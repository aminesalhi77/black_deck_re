namespace BlackDeck;

public interface IDataEventWheelOfFortuneSpin : IDataEventBase, IEventBase
{

	public int Counter
	{
		 get { } //Length: 0
	}

	public ResourceType Currency
	{
		 get { } //Length: 0
	}

	public int CurrencyAmount
	{
		 get { } //Length: 0
	}

	public bool IsGoldSpin
	{
		 get { } //Length: 0
	}

	[Nullable(1)]
	public IReadOnlyList<IDataModelItem> Reward
	{
		[NullableContext(1)]
		 get { } //Length: 0
	}

	public int get_Counter() { }

	public ResourceType get_Currency() { }

	public int get_CurrencyAmount() { }

	public bool get_IsGoldSpin() { }

	[NullableContext(1)]
	public IReadOnlyList<IDataModelItem> get_Reward() { }

}

