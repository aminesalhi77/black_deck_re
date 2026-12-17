namespace BlackDeck.Config;

internal class ConditionTutorialCards : IConditionTutorialCards
{
	public RarityType rarityAny; //Field offset: 0x10
	public int ascendAll; //Field offset: 0x14
	public int heroCount; //Field offset: 0x18

	private override int BlackDeck.IConditionTutorialCards.AscendAll
	{
		private get { } //Length: 8
	}

	private override int BlackDeck.IConditionTutorialCards.HeroCount
	{
		private get { } //Length: 8
	}

	private override RarityType BlackDeck.IConditionTutorialCards.RarityAny
	{
		private get { } //Length: 8
	}

	public ConditionTutorialCards() { }

	private override int BlackDeck.IConditionTutorialCards.get_AscendAll() { }

	private override int BlackDeck.IConditionTutorialCards.get_HeroCount() { }

	private override RarityType BlackDeck.IConditionTutorialCards.get_RarityAny() { }

}

