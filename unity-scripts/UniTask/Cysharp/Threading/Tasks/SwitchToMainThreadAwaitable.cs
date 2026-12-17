using System;
using System.Runtime.CompilerServices;
using System.Threading;

namespace Cysharp.Threading.Tasks;

public struct SwitchToMainThreadAwaitable(PlayerLoopTiming playerLoopTiming, CancellationToken cancellationToken)
{
	public struct Awaiter(PlayerLoopTiming playerLoopTiming, CancellationToken cancellationToken) : ICriticalNotifyCompletion
	{
		private readonly PlayerLoopTiming playerLoopTiming = PlayerLoopTiming.Initialization;

		private readonly CancellationToken cancellationToken = default;

		public bool IsCompleted => false;

		public void GetResult()
		{
		}

		public void UnsafeOnCompleted(Action continuation)
		{
		}
	}

	private readonly PlayerLoopTiming playerLoopTiming = PlayerLoopTiming.Initialization;

	private readonly CancellationToken cancellationToken = default;

	public Awaiter GetAwaiter()
	{
		return default;
	}
}
