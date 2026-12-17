namespace BlackDeck;

public interface IStageCardsConfig
{
	string Name { get; }

	int Level { get; }

	int Count { get; }

	int Rank { get; }

	int Ascension { get; }

	int AccuracyModifier { get; }

	int SpellBlockModifier { get; }

	int CriticalChanceModifier { get; }

	int CriticalDamageModifier { get; }

	int AntiCriticalChanceModifier { get; }

	int AntiCriticalDamageModifier { get; }

	bool IsLeader { get; }

	int GodDeckPosition { get; }
}
