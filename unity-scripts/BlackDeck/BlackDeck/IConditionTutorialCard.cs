namespace BlackDeck;

public interface IConditionTutorialCard
{
	string Id { get; }

	bool NotMaxLvl { get; }

	bool NotMaxAttackAbility { get; }
}
