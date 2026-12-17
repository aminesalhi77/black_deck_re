namespace BlackDeck.Time;

public class UpdateResourceTimersSubTask : IUpdateEverySecondSubTask
{
	[CompilerGenerated]
	private sealed class <GetUpdateResourceTimersData>d__3 : IEnumerable<UpdateResourceTimerRequestData>, IEnumerable, IEnumerator<UpdateResourceTimerRequestData>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private UpdateResourceTimerRequestData <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x28
		private DateTime serverTime; //Field offset: 0x30
		public DateTime <>3__serverTime; //Field offset: 0x38
		private IEnumerator<ResourceTimerData> <>7__wrap1; //Field offset: 0x40

		private override UpdateResourceTimerRequestData System.Collections.Generic.IEnumerator<BlackDeck.Data.UpdateResourceTimerRequestData>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 12
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 92
		}

		[DebuggerHidden]
		public <GetUpdateResourceTimersData>d__3(int <>1__state) { }

		private void <>m__Finally1() { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<UpdateResourceTimerRequestData> System.Collections.Generic.IEnumerable<BlackDeck.Data.UpdateResourceTimerRequestData>.GetEnumerator() { }

		[DebuggerHidden]
		private override UpdateResourceTimerRequestData System.Collections.Generic.IEnumerator<BlackDeck.Data.UpdateResourceTimerRequestData>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[Nullable(1)]
	private readonly List<UpdateResourceTimerRequestData> _updateResourceTimerRequestData; //Field offset: 0x10

	public UpdateResourceTimersSubTask() { }

	public override bool Check(UpdateEverySecondContext context) { }

	public override UniTask Execute(UpdateEverySecondContext context) { }

	[IteratorStateMachine(typeof(<GetUpdateResourceTimersData>d__3))]
	[NullableContext(1)]
	private IEnumerable<UpdateResourceTimerRequestData> GetUpdateResourceTimersData(DateTime serverTime) { }

}

