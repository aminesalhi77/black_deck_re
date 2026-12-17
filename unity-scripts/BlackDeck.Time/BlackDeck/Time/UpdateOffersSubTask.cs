using Cysharp.Threading.Tasks;

namespace BlackDeck.Time;

public class UpdateOffersSubTask : IUpdateEverySecondSubTask
{
	public bool Check(UpdateEverySecondContext context)
	{
		return false;
	}

	public UniTask Execute(UpdateEverySecondContext context)
	{
		return default;
	}

	private bool CheckActiveOffers()
	{
		return false;
	}
}
