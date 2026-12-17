namespace BlackDeck;

public interface IConfigTraitLevel
{
	int StrengthBonus { get; }

	int LevelPoints { get; }

	int ClassPoints { get; }

	int CardRank { get; }

	int CardsCount { get; }

	int CoinPrice { get; }

	int StarDustPrice { get; }

	int Level { get; }

	int AntiCritChance { get; }

	int AntiCritDamage { get; }
}
