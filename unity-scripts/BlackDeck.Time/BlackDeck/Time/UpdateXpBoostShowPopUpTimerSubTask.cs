using Cysharp.Threading.Tasks;

namespace BlackDeck.Time;

public class UpdateXpBoostShowPopUpTimerSubTask : IUpdateEverySecondSubTask
{
	private readonly IXPBoostFeature _xpBoostFeature;

	public UpdateXpBoostShowPopUpTimerSubTask(IXPBoostFeature xpBoostFeature)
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
