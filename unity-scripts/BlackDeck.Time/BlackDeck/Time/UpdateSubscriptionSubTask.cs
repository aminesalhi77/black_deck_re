using Cysharp.Threading.Tasks;

namespace BlackDeck.Time;

public class UpdateSubscriptionSubTask : IUpdateEverySecondSubTask
{
	private readonly IFeatureSubscribe _featureSubscribe;

	private IConfigSubscription? _configSubscription;

	public UpdateSubscriptionSubTask(IFeatureSubscribe featureSubscribe)
	{
	}

	public bool Check(UpdateEverySecondContext context)
	{
		return false;
	}

	public UniTask Execute(UpdateEverySecondContext context)
	{
		return default;
	}
}
