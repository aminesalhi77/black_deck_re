namespace BlackDeck;

public interface IConfigTownHallFaction
{
	int Strength { get; }

	int Cost { get; }

	ConfigEnums.ResourceType ResourceType { get; }
}
