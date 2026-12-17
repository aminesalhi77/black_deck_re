namespace geniikw.DataRenderer2D;

[Nullable(0)]
[NullableContext(1)]
public class IntersectJointDrawer : IJointBuilder
{
	[CompilerGenerated]
	private sealed class <Build>d__2 : IEnumerable<IMesh>, IEnumerable, IEnumerator<IMesh>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private IMesh <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		private Triple triple; //Field offset: 0x24
		public Triple <>3__triple; //Field offset: 0xAC
		[Nullable(0)]
		public IntersectJointDrawer <>4__this; //Field offset: 0x138
		[Nullable(0)]
		private Vertex[] <vertice>5__2; //Field offset: 0x140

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

	public IntersectJointDrawer(ISpline target) { }

	[IteratorStateMachine(typeof(<Build>d__2))]
	public override IEnumerable<IMesh> Build(Triple triple) { }

	private bool ClosestPointsOnTwoLines(out Vector3 closestPointLine1, out Vector3 closestPointLine2, Vector3 linePoint1, Vector3 lineVec1, Vector3 linePoint2, Vector3 lineVec2) { }

}

