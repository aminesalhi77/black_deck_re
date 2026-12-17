using Newtonsoft.Json;

namespace BlackDeck;

public sealed class CardClassUpgradeRequest : BaseRequest<CardClassUpgradeRequest, CardClassUpgradeRequestResult>, IHasSourceData
{
	public ConfigEnums.CardClassType CardClass;

	public SourceData Source { get; }

	[JsonConstructor]
	public CardClassUpgradeRequest()
	{
	}

	public CardClassUpgradeRequest(SourceData source, ConfigEnums.CardClassType cardClass)
	{
	}
}
