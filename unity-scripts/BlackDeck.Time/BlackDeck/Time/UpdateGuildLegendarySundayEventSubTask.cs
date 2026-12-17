using Cysharp.Threading.Tasks;

namespace BlackDeck.Time;

public class UpdateGuildLegendarySundayEventSubTask : IUpdateEverySecondSubTask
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
