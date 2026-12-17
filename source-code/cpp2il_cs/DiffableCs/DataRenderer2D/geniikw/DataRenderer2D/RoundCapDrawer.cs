namespace geniikw.DataRenderer2D;

[Nullable(0)]
[NullableContext(1)]
public class RoundCapDrawer : ICapBuilder
{
	[CompilerGenerated]
	private sealed class <Build>d__2 : IEnumerable<IMesh>, IEnumerable, IEnumerator<IMesh>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private IMesh <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		[Nullable(0)]
		public RoundCapDrawer <>4__this; //Field offset: 0x28
		private bool isEnd; //Field offset: 0x30
		public bool <>3__isEnd; //Field offset: 0x31
		private LinePair pair; //Field offset: 0x34
		public LinePair <>3__pair; //Field offset: 0x94
		private Color <color>5__2; //Field offset: 0xF4
		private Vector3 <position>5__3; //Field offset: 0x104
		private Vector3 <wv>5__4; //Field offset: 0x110
		private float <da>5__5; //Field offset: 0x11C
		private Quaternion <rot>5__6; //Field offset: 0x120
		[Nullable(0)]
		private Vector2[] <uv>5__7; //Field offset: 0x130
		private Vector2 <center>5__8; //Field offset: 0x138
		private float <a>5__9; //Field offset: 0x140

		private override IMesh System.Collections.Generic.IEnumerator<geniikw.DataRenderer2D.IMesh>.Current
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
		public <Build>d__2(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<IMesh> System.Collections.Generic.IEnumerable<geniikw.DataRenderer2D.IMesh>.GetEnumerator() { }

		[DebuggerHidden]
		private override IMesh System.Collections.Generic.IEnumerator<geniikw.DataRenderer2D.IMesh>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	private ISpline _line; //Field offset: 0x10

	public RoundCapDrawer(ISpline target) { }

	[IteratorStateMachine(typeof(<Build>d__2))]
	public override IEnumerable<IMesh> Build(LinePair pair, bool isEnd) { }

}

