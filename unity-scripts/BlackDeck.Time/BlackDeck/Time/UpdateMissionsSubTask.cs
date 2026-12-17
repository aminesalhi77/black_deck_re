using Cysharp.Threading.Tasks;

namespace BlackDeck.Time;

public class UpdateMissionsSubTask : IUpdateEverySecondSubTask
{
	public bool Check(UpdateEverySecondContext context)
	{
		return false;
	}

	public UniTask Execute(UpdateEverySecondContext context)
	{
		return default;
	}
}
