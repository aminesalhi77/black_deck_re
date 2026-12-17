namespace Cysharp.Threading.Tasks;

[Nullable(0)]
[NullableContext(1)]
public class UniTaskSynchronizationContext : SynchronizationContext
{
	[IsReadOnly]
	[Nullable(0)]
	private struct Callback
	{
		private readonly SendOrPostCallback callback; //Field offset: 0x0
		private readonly object state; //Field offset: 0x8

		public void Invoke() { }

	}

	private static SpinLock gate; //Field offset: 0x0
	private static bool dequing; //Field offset: 0x4
	private static int actionListCount; //Field offset: 0x8
	private static Callback[] actionList; //Field offset: 0x10
	private static int waitingListCount; //Field offset: 0x18
	private static Callback[] waitingList; //Field offset: 0x20

	private static UniTaskSynchronizationContext() { }

	internal static void Run() { }

}

