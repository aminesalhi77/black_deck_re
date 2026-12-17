using System;

namespace BlackDeck.Config;

[Serializable]
internal class ConditionTutorialCard : IConditionTutorialCard
{
	public string id;

	public bool notMaxLvl;

	public bool notMaxAttackAbility;

	string IConditionTutorialCard.Id => null;

	bool IConditionTutorialCard.NotMaxLvl => false;

	bool IConditionTutorialCard.NotMaxAttackAbility => false;
}
