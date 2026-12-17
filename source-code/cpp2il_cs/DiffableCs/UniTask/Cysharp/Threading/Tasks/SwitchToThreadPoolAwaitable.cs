namespace Cysharp.Threading.Tasks;

public struct SwitchToThreadPoolAwaitable
{
	[Nullable(0)]
	[NullableContext(1)]
	internal struct Awaiter : ICriticalNotifyCompletion
	{
		private static readonly WaitCallback switchToCallback; //Field offset: 0x0

		public bool IsCompleted
		{
			 get { } //Length: 8
		}

		private static Awaiter() { }

		private static void Callback(object state) { }

		public bool get_IsCompleted() { }

		public void GetResult() { }

		public override void UnsafeOnCompleted(Action continuation) { }

	}


	public Awaiter GetAwaiter() { }

}

