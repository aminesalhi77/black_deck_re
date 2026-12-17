using Newtonsoft.Json;

namespace BlackDeck;

public class DataRequestAdRewardNotEnoughShowed : DataBaseAdRewardClaimRequest<DataRequestAdRewardNotEnoughShowed, DataResultAdRewardNotEnoughShowed>
{
	public bool IsStamina;

	public bool IsSkipTicket;

	[JsonConstructor]
	public DataRequestAdRewardNotEnoughShowed()
	{
	}

	public DataRequestAdRewardNotEnoughShowed(SourceData source, string place, bool isStamina, bool isSkipTicket)
	{
	}
}
