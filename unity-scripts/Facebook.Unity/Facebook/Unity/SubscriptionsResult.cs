using System.Collections.Generic;

namespace Facebook.Unity;

internal class SubscriptionsResult : ResultBase, ISubscriptionsResult, IResult
{
	public IList<Subscription> Subscriptions { get; private set; }

	public SubscriptionsResult(ResultContainer resultContainer)
		: base(null)
	{
	}

	public override string ToString()
	{
		return null;
	}
}
