using Newtonsoft.Json;

namespace BlackDeck;

public sealed class DataRequestResetCardFoil : BaseRequest<DataRequestResetCardFoil, DataResultResetCardFoil>, IHasSourceData
{
	public string CardId;

	public SourceData Source { get; }

	[JsonConstructor]
	public DataRequestResetCardFoil()
	{
	}

	public DataRequestResetCardFoil(string cardId, SourceData source)
	{
	}
}
