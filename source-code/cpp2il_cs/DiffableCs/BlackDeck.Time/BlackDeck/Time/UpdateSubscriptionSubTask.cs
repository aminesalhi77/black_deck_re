namespace BlackDeck.Time;

public class UpdateSubscriptionSubTask : IUpdateEverySecondSubTask
{
	[Nullable(1)]
	private readonly IFeatureSubscribe _featureSubscribe; //Field offset: 0x10
	[Nullable(2)]
	private IConfigSubscription _configSubscription; //Field offset: 0x18

	[NullableContext(1)]
	public UpdateSubscriptionSubTask(IFeatureSubscribe featureSubscribe) { }

	public override bool Check(UpdateEverySecondContext context) { }

	public override UniTask Execute(UpdateEverySecondContext context) { }

}

