namespace BlackDeck.Data;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public sealed class SummonCardRequest : BaseRequest<SummonCardRequest, SummonCardResult>
{
	public string SummonType; //Field offset: 0x48
	public int Amount; //Field offset: 0x50
	public bool IsChipsAndGems; //Field offset: 0x54
	public bool IsRewardAd; //Field offset: 0x55
	public string EventId; //Field offset: 0x58
	[Nullable(2)]
	public string TutorialStageId; //Field offset: 0x60

	public virtual string OperationId
	{
		 get { } //Length: 188
	}

	public SummonCardRequest() { }

	public virtual string get_OperationId() { }

}

