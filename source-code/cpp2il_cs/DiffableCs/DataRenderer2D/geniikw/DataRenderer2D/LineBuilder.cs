namespace geniikw.DataRenderer2D;

[Nullable(0)]
[NullableContext(1)]
public class LineBuilder : IMeshDrawer
{
	[CompilerGenerated]
	private sealed class <Draw>d__6 : IEnumerable<IMesh>, IEnumerable, IEnumerator<IMesh>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private IMesh <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		[Nullable(0)]
		public LineBuilder <>4__this; //Field offset: 0x28
		private bool <ff>5__2; //Field offset: 0x30
		private LinePair <last>5__3; //Field offset: 0x34
		[Nullable(0)]
		private IEnumerator<LinePair> <>7__wrap3; //Field offset: 0x98
		private LinePair <pair>5__5; //Field offset: 0xA0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private IEnumerator<IMesh> <>7__wrap5; //Field offset: 0x100
		[Nullable(0)]
		private IEnumerator<Triple> <>7__wrap6; //Field offset: 0x108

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
		public <Draw>d__6(int <>1__state) { }

		private void <>m__Finally1() { }

		private void <>m__Finally2() { }

		private void <>m__Finally3() { }

		private void <>m__Finally4() { }

		private void <>m__Finally5() { }

		private void <>m__Finally6() { }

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

	[NullableContext(0)]
	internal class Factory
	{

		public Factory() { }

		[NullableContext(1)]
		public static IMeshDrawer Normal(ISpline line, Transform trans) { }

	}

	private readonly IBezierBuilder _bezierDrawer; //Field offset: 0x10
	private readonly IJointBuilder _jointDrawer; //Field offset: 0x18
	private readonly IJointBuilder _jointIntersectDrawer; //Field offset: 0x20
	private readonly ICapBuilder _capDrawer; //Field offset: 0x28
	private readonly ISpline _line; //Field offset: 0x30

	public LineBuilder(IBezierBuilder b, IJointBuilder j, IJointBuilder js, ICapBuilder c, ISpline line) { }

	[IteratorStateMachine(typeof(<Draw>d__6))]
	public override IEnumerable<IMesh> Draw() { }

}

