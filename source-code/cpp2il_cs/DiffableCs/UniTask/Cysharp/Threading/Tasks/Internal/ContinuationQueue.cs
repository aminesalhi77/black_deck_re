namespace Cysharp.Threading.Tasks.Internal;

[Nullable(0)]
[NullableContext(1)]
internal sealed class ContinuationQueue
{
	private readonly PlayerLoopTiming timing; //Field offset: 0x10
	private SpinLock gate; //Field offset: 0x14
	private bool dequing; //Field offset: 0x18
	private int actionListCount; //Field offset: 0x1C
	private Action[] actionList; //Field offset: 0x20
	private int waitingListCount; //Field offset: 0x28
	private Action[] waitingList; //Field offset: 0x30

	public ContinuationQueue(PlayerLoopTiming timing) { }

	public void Enqueue(Action continuation) { }

	public void Run() { }

	[DebuggerHidden]
	private void RunCore() { }

}

