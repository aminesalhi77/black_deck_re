namespace BlackDeck;

public interface IResourceDropValue
{
	ConfigEnums.ResourceType ResourceType { get; }

	int Value { get; }
}
