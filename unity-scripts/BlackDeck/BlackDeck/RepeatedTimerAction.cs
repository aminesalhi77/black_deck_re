using System;
using System.Threading;
using Cysharp.Threading.Tasks;

namespace BlackDeck;

public class RepeatedTimerAction : ITimeModuleTask, ITimeModuleSubTask
{
	private readonly Action _action;

	private readonly double _intervalSeconds;

	public DateTime Time { get; private set; }

	public RepeatedTimerAction(Action action, double intervalSeconds)
	{
	}

	public UniTask Execute(DateTime timeUtc, CancellationToken cancellationToken)
	{
		return default;
	}
}
