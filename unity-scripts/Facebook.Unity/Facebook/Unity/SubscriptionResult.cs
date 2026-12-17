namespace Facebook.Unity;

internal class SubscriptionResult : ResultBase, ISubscriptionResult, IResult
{
	public Subscription Subscription { get; private set; }

	public SubscriptionResult(ResultContainer resultContainer)
		: base(null)
	{
	}

	public override string ToString()
	{
		return null;
	}
}
