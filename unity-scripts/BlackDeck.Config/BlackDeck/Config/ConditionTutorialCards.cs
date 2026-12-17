using System;

namespace BlackDeck.Config;

[Serializable]
internal class ConditionTutorialCards : IConditionTutorialCards
{
	public ConfigEnums.RarityType rarityAny;

	public int ascendAll;

	public int heroCount;

	ConfigEnums.RarityType IConditionTutorialCards.RarityAny => ConfigEnums.RarityType.None;

	int IConditionTutorialCards.AscendAll => 0;

	int IConditionTutorialCards.HeroCount => 0;
}
