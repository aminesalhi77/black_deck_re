namespace BlackDeck;

public interface IDataLootConfig
{
	int Limit { get; }

	ConfigEnums.LootMode Mode { get; }

	string ParameterA { get; }

	int ParameterB { get; }

	int ParameterC { get; }
}
