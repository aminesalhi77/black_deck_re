namespace BlackDeck;

public interface IConfigConverterItem
{
	string Id { get; }

	string Category { get; }

	ConfigEnums.ResourceType InputResource { get; }

	int InputAmount { get; }

	ConfigEnums.ResourceType OutputResource { get; }

	int OutputAmount { get; }
}
