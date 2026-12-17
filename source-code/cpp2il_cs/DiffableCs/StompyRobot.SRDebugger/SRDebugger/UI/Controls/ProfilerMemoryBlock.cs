namespace SRDebugger.UI.Controls;

[Nullable(0)]
[NullableContext(1)]
public class ProfilerMemoryBlock : SRMonoBehaviourEx
{
	[CompilerGenerated]
	private sealed class <CleanUp>d__8 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		[Nullable(0)]
		private object <>2__current; //Field offset: 0x18
		[Nullable(0)]
		public ProfilerMemoryBlock <>4__this; //Field offset: 0x20

		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 8
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 8
		}

		[DebuggerHidden]
		public <CleanUp>d__8(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	private float _lastRefresh; //Field offset: 0x30
	[RequiredField]
	public Text CurrentUsedText; //Field offset: 0x38
	[RequiredField]
	public Slider Slider; //Field offset: 0x40
	[RequiredField]
	public Text TotalAllocatedText; //Field offset: 0x48

	public ProfilerMemoryBlock() { }

	[IteratorStateMachine(typeof(<CleanUp>d__8))]
	private IEnumerator CleanUp() { }

	protected virtual void OnEnable() { }

	public void TriggerCleanup() { }

	public void TriggerRefresh() { }

	protected virtual void Update() { }

}

