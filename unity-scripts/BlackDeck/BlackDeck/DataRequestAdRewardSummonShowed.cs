using Newtonsoft.Json;

namespace BlackDeck;

public class DataRequestAdRewardSummonShowed : DataBaseAdRewardClaimRequest<DataRequestAdRewardSummonShowed, DataResultAdRewardSummonShowed>
{
	public bool IsSkipTicket;

	[JsonConstructor]
	public DataRequestAdRewardSummonShowed()
	{
	}

	public DataRequestAdRewardSummonShowed(SourceData source, string place, bool isSkipTicket)
	{
	}
}
