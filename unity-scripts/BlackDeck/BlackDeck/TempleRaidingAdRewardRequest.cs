namespace BlackDeck;

public sealed class TempleRaidingAdRewardRequest : BaseRequest<TempleRaidingAdRewardRequest, TempleRaidingAdRewardResult>
{
	public SourceData Source;

	public string EventId;
}
