namespace BlackDeck;

[NullableContext(1)]
public interface IConfigCampaignStage
{

	public int CardsForStars2
	{
		 get { } //Length: 0
	}

	public int CardsForStars3
	{
		 get { } //Length: 0
	}

	public float PowerDifferenceExponent
	{
		 get { } //Length: 0
	}

	public bool RandomPosition
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IStageCardsConfig> StageCards
	{
		 get { } //Length: 0
	}

	public int StageID
	{
		 get { } //Length: 0
	}

	public int get_CardsForStars2() { }

	public int get_CardsForStars3() { }

	public float get_PowerDifferenceExponent() { }

	public bool get_RandomPosition() { }

	public IReadOnlyList<IStageCardsConfig> get_StageCards() { }

	public int get_StageID() { }

}

