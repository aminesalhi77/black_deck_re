namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
public abstract class BaseRewardClaimRequest : BaseRequest<TRequest, TResult>, IHasSourceData
{
	protected SourceData source; //Field offset: 0x0

	public override SourceData Source
	{
		 get { } //Length: 12
		 set { } //Length: 16
	}

	public BaseRewardClaimRequest`2() { }

	public BaseRewardClaimRequest`2(SourceData source) { }

	public override SourceData get_Source() { }

	public void set_Source(SourceData value) { }

}

