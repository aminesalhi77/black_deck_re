namespace BlackDeck;

public interface IConfigFoilLevel
{
	int FoilLevel { get; }

	float Power { get; }

	float CriticalChance { get; }

	float CriticalDamage { get; }

	int GetFoilLevelPrice(ConfigEnums.RarityType rarityType);
}
