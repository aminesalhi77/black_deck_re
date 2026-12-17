namespace geniikw.DataRenderer2D;

[Nullable(0)]
[NullableContext(1)]
public struct Spline : IEnumerable<Point>, IEnumerable
{
	[CompilerGenerated]
	private sealed class <get_AllPair>d__36 : IEnumerable<Point[]>, IEnumerable, IEnumerator<Point[]>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private Point[] <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		public Spline <>4__this; //Field offset: 0x28
		public Spline <>3__<>4__this; //Field offset: 0xD0
		private bool <first>5__2; //Field offset: 0x178
		private Point <firstPoint>5__3; //Field offset: 0x17C
		private int <count>5__4; //Field offset: 0x1A4
		[Nullable(0)]
		private IEnumerator<Point> <>7__wrap4; //Field offset: 0x1A8
		private Point <p>5__6; //Field offset: 0x1B0

		private override Point[] System.Collections.Generic.IEnumerator<geniikw.DataRenderer2D.Point[]>.Current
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
		public <get_AllPair>d__36(int <>1__state) { }

		private void <>m__Finally1() { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<Point[]> System.Collections.Generic.IEnumerable<geniikw.DataRenderer2D.Point[]>.GetEnumerator() { }

		[DebuggerHidden]
		private override Point[] System.Collections.Generic.IEnumerator<geniikw.DataRenderer2D.Point[]>.get_Current() { }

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
	private sealed class <get_TargetPairList>d__38 : IEnumerable<LinePair>, IEnumerable, IEnumerator<LinePair>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private LinePair <>2__current; //Field offset: 0x14
		private int <>l__initialThreadId; //Field offset: 0x74
		public Spline <>4__this; //Field offset: 0x78
		public Spline <>3__<>4__this; //Field offset: 0x120
		private float <l>5__2; //Field offset: 0x1C8
		private float <ls>5__3; //Field offset: 0x1CC
		private float <le>5__4; //Field offset: 0x1D0
		private float <pe>5__5; //Field offset: 0x1D4
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private IEnumerator<Point[]> <>7__wrap5; //Field offset: 0x1D8

		private override LinePair System.Collections.Generic.IEnumerator<geniikw.DataRenderer2D.Spline.LinePair>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 16
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 100
		}

		[DebuggerHidden]
		public <get_TargetPairList>d__38(int <>1__state) { }

		private void <>m__Finally1() { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<LinePair> System.Collections.Generic.IEnumerable<geniikw.DataRenderer2D.Spline.LinePair>.GetEnumerator() { }

		[DebuggerHidden]
		private override LinePair System.Collections.Generic.IEnumerator<geniikw.DataRenderer2D.Spline.LinePair>.get_Current() { }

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
	private sealed class <get_TripleList>d__41 : IEnumerable<Triple>, IEnumerable, IEnumerator<Triple>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private Triple <>2__current; //Field offset: 0x14
		private int <>l__initialThreadId; //Field offset: 0x9C
		public Spline <>4__this; //Field offset: 0xA0
		public Spline <>3__<>4__this; //Field offset: 0x148
		private Mode <mode>5__2; //Field offset: 0x1F0
		private float <sr>5__3; //Field offset: 0x1F4
		private float <er>5__4; //Field offset: 0x1F8
		[Nullable(0)]
		private Gradient <color>5__5; //Field offset: 0x200
		private float <l>5__6; //Field offset: 0x208
		private float <ls>5__7; //Field offset: 0x20C
		private float <le>5__8; //Field offset: 0x210
		private float <c>5__9; //Field offset: 0x214
		private Point <fB>5__10; //Field offset: 0x218
		private bool <ff>5__11; //Field offset: 0x240
		private Point <sB>5__12; //Field offset: 0x244
		private bool <sf>5__13; //Field offset: 0x26C
		private int <index>5__14; //Field offset: 0x270
		[Nullable(0)]
		private IEnumerator<Point> <>7__wrap14; //Field offset: 0x278
		private Point <p>5__16; //Field offset: 0x280

		private override Triple System.Collections.Generic.IEnumerator<geniikw.DataRenderer2D.Spline.Triple>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 16
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 100
		}

		[DebuggerHidden]
		public <get_TripleList>d__41(int <>1__state) { }

		private void <>m__Finally1() { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<Triple> System.Collections.Generic.IEnumerable<geniikw.DataRenderer2D.Spline.Triple>.GetEnumerator() { }

		[DebuggerHidden]
		private override Triple System.Collections.Generic.IEnumerator<geniikw.DataRenderer2D.Spline.Triple>.get_Current() { }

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
	private sealed class <GetEnumerator>d__16 : IEnumerator<Point>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private Point <>2__current; //Field offset: 0x14
		public Spline <>4__this; //Field offset: 0x40
		[Nullable(0)]
		private Enumerator<Point> <>7__wrap1; //Field offset: 0xE8

		private override Point System.Collections.Generic.IEnumerator<geniikw.DataRenderer2D.Point>.Current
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
		public <GetEnumerator>d__16(int <>1__state) { }

		private void <>m__Finally1() { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override Point System.Collections.Generic.IEnumerator<geniikw.DataRenderer2D.Point>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class <TripleEnumerator>d__17 : IEnumerable<Point>, IEnumerable, IEnumerator<Point>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private Point <>2__current; //Field offset: 0x14
		private int <>l__initialThreadId; //Field offset: 0x3C
		public Spline <>4__this; //Field offset: 0x40
		public Spline <>3__<>4__this; //Field offset: 0xE8
		[Nullable(0)]
		private Enumerator<Point> <>7__wrap1; //Field offset: 0x190

		private override Point System.Collections.Generic.IEnumerator<geniikw.DataRenderer2D.Point>.Current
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
		public <TripleEnumerator>d__17(int <>1__state) { }

		private void <>m__Finally1() { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<Point> System.Collections.Generic.IEnumerable<geniikw.DataRenderer2D.Point>.GetEnumerator() { }

		[DebuggerHidden]
		private override Point System.Collections.Generic.IEnumerator<geniikw.DataRenderer2D.Point>.get_Current() { }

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
	internal enum LineMode
	{
		SplineMode = 0,
		BezierMode = 1,
	}

	[NullableContext(0)]
	internal struct LinePair
	{
		public Point n0; //Field offset: 0x0
		public Point n1; //Field offset: 0x28
		public float sRatio; //Field offset: 0x50
		public float eRatio; //Field offset: 0x54
		public float start; //Field offset: 0x58
		public float end; //Field offset: 0x5C

		public float Length
		{
			 get { } //Length: 84
		}

		public float RatioLength
		{
			 get { } //Length: 12
		}

		public LinePair(Point n0, Point n1, float s, float e, float sr, float er) { }

		public float get_Length() { }

		public float get_RatioLength() { }

		public Vector3 GetDirection(float r) { }

		public float GetDT(float divideLength) { }

		public Vector3 GetPoisition(float r) { }

		public float GetWidth(float t) { }

	}

	[NullableContext(0)]
	internal struct Triple
	{
		private Point previous; //Field offset: 0x0
		private Point target; //Field offset: 0x28
		private Point next; //Field offset: 0x50
		private Color color; //Field offset: 0x78

		public Vector3 BackDirection
		{
			 get { } //Length: 72
		}

		public Color CurrentColor
		{
			 get { } //Length: 12
		}

		public float CurrentWidth
		{
			 get { } //Length: 8
		}

		public Vector3 ForwardDirection
		{
			 get { } //Length: 72
		}

		public Vector3 Position
		{
			 get { } //Length: 12
		}

		public Triple(Point p, Point c, Point n, Color cl) { }

		public Vector3 get_BackDirection() { }

		public Color get_CurrentColor() { }

		public float get_CurrentWidth() { }

		public Vector3 get_ForwardDirection() { }

		public Vector3 get_Position() { }

	}

	[SerializeField]
	private LineMode mode; //Field offset: 0x0
	[SerializeField]
	private LinePair pair; //Field offset: 0x4
	[SerializeField]
	private List<Point> points; //Field offset: 0x68
	[CompilerGenerated]
	private Action EditCallBack; //Field offset: 0x70
	public MonoBehaviour owner; //Field offset: 0x78
	public LineOption option; //Field offset: 0x80

	public event Action EditCallBack
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	public float AllLength
	{
		 get { } //Length: 852
	}

	private IEnumerable<Point[]> AllPair
	{
		[IteratorStateMachine(typeof(<get_AllPair>d__36))]
		private get { } //Length: 136
	}

	public int Count
	{
		 get { } //Length: 92
	}

	public static Spline Default
	{
		 get { } //Length: 928
	}

	public float Length
	{
		 get { } //Length: 848
	}

	public IEnumerable<LinePair> TargetPairList
	{
		[IteratorStateMachine(typeof(<get_TargetPairList>d__38))]
		 get { } //Length: 136
	}

	public IEnumerable<Triple> TripleList
	{
		[IteratorStateMachine(typeof(<get_TripleList>d__41))]
		 get { } //Length: 136
	}

	[CompilerGenerated]
	public void add_EditCallBack(Action value) { }

	public void Clear() { }

	public void EditPoint(int idx, Vector3 worldPos, float width) { }

	public void EditPoint(int idx, Vector3 worldPos, Vector3 nOffset, Vector3 pOffset, float width) { }

	public void EditPoint(Vector3 worldPos) { }

	public void EditPoint(int idx, Point p) { }

	public float get_AllLength() { }

	[IteratorStateMachine(typeof(<get_AllPair>d__36))]
	private IEnumerable<Point[]> get_AllPair() { }

	public int get_Count() { }

	public static Spline get_Default() { }

	public float get_Length() { }

	[IteratorStateMachine(typeof(<get_TargetPairList>d__38))]
	public IEnumerable<LinePair> get_TargetPairList() { }

	[IteratorStateMachine(typeof(<get_TripleList>d__41))]
	public IEnumerable<Triple> get_TripleList() { }

	private int GetCount() { }

	public Vector3 GetDirection(float ratio) { }

	[IteratorStateMachine(typeof(<GetEnumerator>d__16))]
	public override IEnumerator<Point> GetEnumerator() { }

	private Point GetFirstPoint() { }

	private Point GetLastPoint() { }

	public Vector3 GetPosition(float ratio) { }

	public void Initialize() { }

	public Point Pop() { }

	public void Push(Point p) { }

	public void Push() { }

	public void Push(Vector3 worldPosition, Vector3 nextOffset, Vector3 prevOffset, float width) { }

	[CompilerGenerated]
	public void remove_EditCallBack(Action value) { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	[IteratorStateMachine(typeof(<TripleEnumerator>d__17))]
	public IEnumerable<Point> TripleEnumerator() { }

}

