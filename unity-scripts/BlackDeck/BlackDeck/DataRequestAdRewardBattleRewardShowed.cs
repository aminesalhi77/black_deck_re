using Newtonsoft.Json;

namespace BlackDeck;

public sealed class DataRequestAdRewardBattleRewardShowed : DataBaseAdRewardClaimRequest<DataRequestAdRewardBattleRewardShowed, DataResultAdRewardBattleRewardShowed>
{
	public string Category { get; }

	public string Tag { get; }

	public bool IsSkipTicket { get; }

	[JsonConstructor]
	public DataRequestAdRewardBattleRewardShowed()
	{
	}

	public DataRequestAdRewardBattleRewardShowed(SourceData source, bool isSkipTicket, string place, string category, string tag)
	{
	}
}
