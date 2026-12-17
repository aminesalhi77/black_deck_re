namespace Facebook.Unity;

internal class SubscriptionsResult : ResultBase, ISubscriptionsResult, IResult
{
	[CompilerGenerated]
	private IList<Subscription> <Subscriptions>k__BackingField; //Field offset: 0x50

	public private override IList<Subscription> Subscriptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public SubscriptionsResult(ResultContainer resultContainer) { }

	[CompilerGenerated]
	public override IList<Subscription> get_Subscriptions() { }

	[CompilerGenerated]
	private void set_Subscriptions(IList<Subscription> value) { }

	public virtual string ToString() { }

}

