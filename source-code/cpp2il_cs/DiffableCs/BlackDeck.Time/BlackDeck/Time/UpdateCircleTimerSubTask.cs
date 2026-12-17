namespace BlackDeck.Time;

public class UpdateCircleTimerSubTask : IUpdateEverySecondSubTask
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass3_0
	{
		public UpdateEverySecondContext context; //Field offset: 0x10

		public <>c__DisplayClass3_0() { }

		internal UniTask<DataRequestUpdateCircleTimer> <Execute>b__0(DataRequestUpdateCircleTimer x) { }

	}

	[CompilerGenerated]
	private sealed class <CreateUpdateTimersRequest>d__4 : IEnumerable<DataRequestUpdateCircleTimer>, IEnumerable, IEnumerator<DataRequestUpdateCircleTimer>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		[Nullable(1)]
		private DataRequestUpdateCircleTimer <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		public UpdateCircleTimerSubTask <>4__this; //Field offset: 0x28
		private DateTime time; //Field offset: 0x30
		public DateTime <>3__time; //Field offset: 0x38
		private Enumerator<TimersType> <>7__wrap1; //Field offset: 0x40

		private override DataRequestUpdateCircleTimer System.Collections.Generic.IEnumerator<BlackDeck.Data.DataRequestUpdateCircleTimer>.Current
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
		public <CreateUpdateTimersRequest>d__4(int <>1__state) { }

		private void <>m__Finally1() { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<DataRequestUpdateCircleTimer> System.Collections.Generic.IEnumerable<BlackDeck.Data.DataRequestUpdateCircleTimer>.GetEnumerator() { }

		[DebuggerHidden]
		private override DataRequestUpdateCircleTimer System.Collections.Generic.IEnumerator<BlackDeck.Data.DataRequestUpdateCircleTimer>.get_Current() { }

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
	private readonly List<TimersType> _timersTypesForUpdate; //Field offset: 0x10

	public UpdateCircleTimerSubTask() { }

	public override bool Check(UpdateEverySecondContext context) { }

	[IteratorStateMachine(typeof(<CreateUpdateTimersRequest>d__4))]
	[NullableContext(1)]
	private IEnumerable<DataRequestUpdateCircleTimer> CreateUpdateTimersRequest(DateTime time) { }

	public override UniTask Execute(UpdateEverySecondContext context) { }

	public static bool IsUpdateCircleTimer(TimersType timersType, DateTime serverTime) { }

}

