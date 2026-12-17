namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
internal class ConditionTutorialCard : IConditionTutorialCard
{
	public string id; //Field offset: 0x10
	public bool notMaxLvl; //Field offset: 0x18
	public bool notMaxAttackAbility; //Field offset: 0x19

	private override string BlackDeck.IConditionTutorialCard.Id
	{
		private get { } //Length: 8
	}

	private override bool BlackDeck.IConditionTutorialCard.NotMaxAttackAbility
	{
		private get { } //Length: 8
	}

	private override bool BlackDeck.IConditionTutorialCard.NotMaxLvl
	{
		private get { } //Length: 8
	}

	public ConditionTutorialCard() { }

	private override string BlackDeck.IConditionTutorialCard.get_Id() { }

	private override bool BlackDeck.IConditionTutorialCard.get_NotMaxAttackAbility() { }

	private override bool BlackDeck.IConditionTutorialCard.get_NotMaxLvl() { }

}

