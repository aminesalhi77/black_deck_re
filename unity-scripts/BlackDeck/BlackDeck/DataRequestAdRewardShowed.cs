using Newtonsoft.Json;

namespace BlackDeck;

public class DataRequestAdRewardShowed : BaseRequest<DataRequestAdRewardShowed, DataResultAdRewardShowed>
{
	public bool IsSkipTicket;

	public SourceData Source;

	public string Place;

	[JsonConstructor]
	public DataRequestAdRewardShowed()
	{
	}

	public DataRequestAdRewardShowed(SourceData source, string place, bool isSkipTicket)
	{
	}
}
