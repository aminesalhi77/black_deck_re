using System;
using Cysharp.Threading.Tasks;

namespace BlackDeck.Time;

public class UpdateFuseSubTask : IUpdateEverySecondSubTask
{
	public bool Check(UpdateEverySecondContext context)
	{
		return false;
	}

	public UniTask Execute(UpdateEverySecondContext context)
	{
		return default;
	}

	private bool IsUpdateFuse(DateTime time)
	{
		return false;
	}
}
