namespace BlackDeck;

public interface IDataResource
{
	ConfigEnums.ResourceType ResourceType { get; }

	int Count { get; }
}
