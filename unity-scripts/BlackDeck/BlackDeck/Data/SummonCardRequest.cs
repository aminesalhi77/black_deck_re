namespace BlackDeck.Data;

public sealed class SummonCardRequest : BaseRequest<SummonCardRequest, SummonCardResult>
{
	public string SummonType;

	public int Amount;

	public bool IsChipsAndGems;

	public bool IsRewardAd;

	public string EventId;

	public string? TutorialStageId;

	public override string OperationId => null;
}
