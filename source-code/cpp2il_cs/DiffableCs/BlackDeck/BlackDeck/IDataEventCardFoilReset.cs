namespace BlackDeck;

public interface IDataEventCardFoilReset : IDataEventBase, IEventBase
{

	[Nullable(1)]
	public string CardId
	{
		[NullableContext(1)]
		 get { } //Length: 0
	}

	public int LeftFoilCardsCount
	{
		 get { } //Length: 0
	}

	public int ResetLevelsCount
	{
		 get { } //Length: 0
	}

	public int ReturnEssenceAmount
	{
		 get { } //Length: 0
	}

	public SourceData Source
	{
		 get { } //Length: 0
	}

	[NullableContext(1)]
	public string get_CardId() { }

	public int get_LeftFoilCardsCount() { }

	public int get_ResetLevelsCount() { }

	public int get_ReturnEssenceAmount() { }

	public SourceData get_Source() { }

}

