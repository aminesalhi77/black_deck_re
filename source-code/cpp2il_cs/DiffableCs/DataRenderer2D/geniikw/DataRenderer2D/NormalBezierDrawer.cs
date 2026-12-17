namespace geniikw.DataRenderer2D;

[Nullable(0)]
[NullableContext(1)]
public class NormalBezierDrawer : IBezierBuilder
{
	[CompilerGenerated]
	private sealed class <Build>d__2 : IEnumerable<IMesh>, IEnumerable, IEnumerator<IMesh>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private IMesh <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		[Nullable(0)]
		public NormalBezierDrawer <>4__this; //Field offset: 0x28
		private LinePair pair; //Field offset: 0x30
		public LinePair <>3__pair; //Field offset: 0x90
		private Spline <LineData>5__2; //Field offset: 0xF0
		private float <dt>5__3; //Field offset: 0x198
		private Vector3 <prv1>5__4; //Field offset: 0x19C
		private Vector3 <prv2>5__5; //Field offset: 0x1A8
		private float <t>5__6; //Field offset: 0x1B4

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

	private readonly ISpline _line; //Field offset: 0x10

	public NormalBezierDrawer(ISpline line) { }

	[IteratorStateMachine(typeof(<Build>d__2))]
	public override IEnumerable<IMesh> Build(LinePair pair) { }

}

