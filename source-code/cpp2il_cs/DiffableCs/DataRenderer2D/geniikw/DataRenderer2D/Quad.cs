namespace geniikw.DataRenderer2D;

[Nullable(0)]
[NullableContext(1)]
public struct Quad : IMesh
{
	[CompilerGenerated]
	private sealed class <get_Triangles>d__9 : IEnumerable<Int32>, IEnumerable, IEnumerator<Int32>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private int <>2__current; //Field offset: 0x14
		private int <>l__initialThreadId; //Field offset: 0x18
		public Quad <>4__this; //Field offset: 0x1C
		public Quad <>3__<>4__this; //Field offset: 0xAC
		[Nullable(0)]
		private Int32[] <>7__wrap1; //Field offset: 0x140
		private int <>7__wrap2; //Field offset: 0x148

		private override int System.Collections.Generic.IEnumerator<System.Int32>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 8
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 92
		}

		[DebuggerHidden]
		public <get_Triangles>d__9(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<Int32> System.Collections.Generic.IEnumerable<System.Int32>.GetEnumerator() { }

		[DebuggerHidden]
		private override int System.Collections.Generic.IEnumerator<System.Int32>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class <get_Vertices>d__7 : IEnumerable<Vertex>, IEnumerable, IEnumerator<Vertex>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private Vertex <>2__current; //Field offset: 0x14
		private int <>l__initialThreadId; //Field offset: 0x38
		public Quad <>4__this; //Field offset: 0x3C
		public Quad <>3__<>4__this; //Field offset: 0xCC

		private override Vertex System.Collections.Generic.IEnumerator<geniikw.DataRenderer2D.Vertex>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 24
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 104
		}

		[DebuggerHidden]
		public <get_Vertices>d__7(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<Vertex> System.Collections.Generic.IEnumerable<geniikw.DataRenderer2D.Vertex>.GetEnumerator() { }

		[DebuggerHidden]
		private override Vertex System.Collections.Generic.IEnumerator<geniikw.DataRenderer2D.Vertex>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	private Vertex _p0; //Field offset: 0x0
	private Vertex _p1; //Field offset: 0x24
	private Vertex _p2; //Field offset: 0x48
	private Vertex _p3; //Field offset: 0x6C

	public override IEnumerable<Int32> Triangles
	{
		[IteratorStateMachine(typeof(<get_Triangles>d__9))]
		 get { } //Length: 124
	}

	public override IEnumerable<Vertex> Vertices
	{
		[IteratorStateMachine(typeof(<get_Vertices>d__7))]
		 get { } //Length: 124
	}

	public Quad(Vertex p0, Vertex p1, Vertex p2, Vertex p3) { }

	public Quad(Vector2 size, Vector2 center, Color color) { }

	[IteratorStateMachine(typeof(<get_Triangles>d__9))]
	public override IEnumerable<Int32> get_Triangles() { }

	[IteratorStateMachine(typeof(<get_Vertices>d__7))]
	public override IEnumerable<Vertex> get_Vertices() { }

}

