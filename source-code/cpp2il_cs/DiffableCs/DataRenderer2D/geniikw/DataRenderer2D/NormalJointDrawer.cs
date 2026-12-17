namespace geniikw.DataRenderer2D;

[Nullable(0)]
[NullableContext(1)]
public class NormalJointDrawer : IJointBuilder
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
		public NormalJointDrawer <>4__this; //Field offset: 0x138
		private Vector3 <p0>5__2; //Field offset: 0x140
		private float <angle>5__3; //Field offset: 0x14C
		private float <da>5__4; //Field offset: 0x150
		private Quaternion <rot>5__5; //Field offset: 0x154
		private Vector3 <d>5__6; //Field offset: 0x164
		[Nullable(0)]
		private Vector2[] <uv>5__7; //Field offset: 0x170
		private Vector2 <center>5__8; //Field offset: 0x178
		private float <a>5__9; //Field offset: 0x180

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

	public NormalJointDrawer(ISpline target) { }

	[IteratorStateMachine(typeof(<Build>d__2))]
	public override IEnumerable<IMesh> Build(Triple triple) { }

}

