using System;
using Cysharp.Threading.Tasks;

namespace BlackDeck.Time;

public class DungeonsCheckStateSubTask : IUpdateEverySecondSubTask
{
	public bool Check(UpdateEverySecondContext context)
	{
		return false;
	}

	public UniTask Execute(UpdateEverySecondContext context)
	{
		return default;
	}

	private bool IdDungeonsCheckState(DateTime time)
	{
		return false;
	}

	private bool IdUpdateDungeonTimers(IDataModelProgressDungeon progress, DateTime now)
	{
		return false;
	}
}
