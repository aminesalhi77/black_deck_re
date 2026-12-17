namespace BlackDeck;

public interface IConfigCardSkinStatLevel
{
	int Level { get; }

	ConfigEnums.AbilityStatsType PrimaryStatType { get; }

	float PrimaryStatValue { get; }

	ConfigEnums.AbilityStatsType BonusStatType { get; }

	float BonusStatValue { get; }
}
