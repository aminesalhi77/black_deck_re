using Cysharp.Threading.Tasks;

namespace BlackDeck.Time;

public class UpdateCodexSubTask : IUpdateEverySecondSubTask
{
	private readonly IFeatureCodex _featureCodex;

	public UpdateCodexSubTask(IFeatureCodex featureCodex)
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
