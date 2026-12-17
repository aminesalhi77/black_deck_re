namespace BlackDeck;

[NullableContext(1)]
public interface IConfigGuildBossCard
{

	public IStageCardsConfig Card
	{
		 get { } //Length: 0
	}

	public int Limit
	{
		 get { } //Length: 0
	}

	public int Weight
	{
		 get { } //Length: 0
	}

	public IStageCardsConfig get_Card() { }

	public int get_Limit() { }

	public int get_Weight() { }

}

