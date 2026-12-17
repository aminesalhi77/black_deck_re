using System;
using System.Runtime.CompilerServices;

namespace Cysharp.Threading.Tasks;

public readonly struct YieldAwaitable(PlayerLoopTiming timing)
{
	public readonly struct Awaiter(PlayerLoopTiming timing) : ICriticalNotifyCompletion
	{
		private readonly PlayerLoopTiming timing = PlayerLoopTiming.Initialization;

		public bool IsCompleted => false;

		public void GetResult()
		{
		}

		public void UnsafeOnCompleted(Action continuation)
		{
		}
	}

	private readonly PlayerLoopTiming timing = PlayerLoopTiming.Initialization;

	public Awaiter GetAwaiter()
	{
		return default;
	}
}
