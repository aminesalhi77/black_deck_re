namespace BlackDeck;

public interface IDataAI
{
	ConfigEnums.AIMode Mode { get; }

	float Level { get; }

	float PerfectChance { get; }

	float ErrorChance { get; }

	float RangedMultiplier { get; }

	float Aggressiveness { get; }
}
