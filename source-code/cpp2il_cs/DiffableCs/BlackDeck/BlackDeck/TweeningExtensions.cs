namespace BlackDeck;

[Extension]
[Nullable(0)]
[NullableContext(1)]
public static class TweeningExtensions
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass0_0
	{
		[Nullable(0)]
		public Image target; //Field offset: 0x10

		public <>c__DisplayClass0_0() { }

		internal Color <Fade>b__0() { }

		internal void <Fade>b__1(Color x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass1_0
	{
		[Nullable(0)]
		public CanvasGroup target; //Field offset: 0x10

		public <>c__DisplayClass1_0() { }

		internal float <Fade>b__0() { }

		internal void <Fade>b__1(float x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass10_0
	{
		[Nullable(0)]
		public Transform target; //Field offset: 0x10

		public <>c__DisplayClass10_0() { }

		internal Quaternion <LocalRotate>b__0() { }

		internal void <LocalRotate>b__1(Quaternion x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass11_0
	{
		[Nullable(0)]
		public Transform target; //Field offset: 0x10

		public <>c__DisplayClass11_0() { }

		internal Vector3 <ShakeRotation>b__0() { }

		internal void <ShakeRotation>b__1(Vector3 x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass12_0
	{
		[Nullable(0)]
		public Transform target; //Field offset: 0x10

		public <>c__DisplayClass12_0() { }

		internal Vector3 <ShakePosition>b__0() { }

		internal void <ShakePosition>b__1(Vector3 x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass13_0
	{
		[Nullable(0)]
		public Material target; //Field offset: 0x10
		[Nullable(0)]
		public string property; //Field offset: 0x18

		public <>c__DisplayClass13_0() { }

		internal float <Float>b__0() { }

		internal void <Float>b__1(float x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass14_0
	{
		[Nullable(0)]
		public Slider target; //Field offset: 0x10

		public <>c__DisplayClass14_0() { }

		internal float <Value>b__0() { }

		internal void <Value>b__1(float x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		[Nullable(0)]
		public Graphic target; //Field offset: 0x10

		public <>c__DisplayClass2_0() { }

		internal Color <Fade>b__0() { }

		internal void <Fade>b__1(Color x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass3_0
	{
		[Nullable(0)]
		public Transform target; //Field offset: 0x10

		public <>c__DisplayClass3_0() { }

		internal Vector3 <Scale>b__0() { }

		internal void <Scale>b__1(Vector3 x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_0
	{
		[Nullable(0)]
		public Transform target; //Field offset: 0x10

		public <>c__DisplayClass4_0() { }

		internal Vector3 <Scale>b__0() { }

		internal void <Scale>b__1(Vector3 localScale) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass5_0
	{
		[Nullable(0)]
		public Transform target; //Field offset: 0x10

		public <>c__DisplayClass5_0() { }

		internal Vector3 <Move>b__0() { }

		internal void <Move>b__1(Vector3 x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass6_0
	{
		[Nullable(0)]
		public Transform target; //Field offset: 0x10

		public <>c__DisplayClass6_0() { }

		internal Vector3 <LocalMove>b__0() { }

		internal void <LocalMove>b__1(Vector3 x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass7_0
	{
		[Nullable(0)]
		public RectTransform target; //Field offset: 0x10

		public <>c__DisplayClass7_0() { }

		internal Vector2 <AnchorPosY>b__0() { }

		internal void <AnchorPosY>b__1(Vector2 x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass8_0
	{
		[Nullable(0)]
		public Transform target; //Field offset: 0x10

		public <>c__DisplayClass8_0() { }

		internal Vector3 <LocalMoveY>b__0() { }

		internal void <LocalMoveY>b__1(Vector3 x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass9_0
	{
		[Nullable(0)]
		public Transform target; //Field offset: 0x10

		public <>c__DisplayClass9_0() { }

		internal Quaternion <Rotate>b__0() { }

		internal void <Rotate>b__1(Quaternion x) { }

	}

	[CompilerGenerated]
	private struct <AsyncWaitForCompletion>d__19 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public Tween t; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		private Awaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}


	[Extension]
	public static TweenerCore<Vector2, Vector2, VectorOptions> AnchorPosY(RectTransform target, float endValue, float duration, TweenCallback action = null, bool animation = true) { }

	[AsyncStateMachine(typeof(<AsyncWaitForCompletion>d__19))]
	[Extension]
	public static UniTask AsyncWaitForCompletion(Tween t, CancellationToken token) { }

	public static Tween DelayedCall(float delay, TweenCallback callback, bool ignoreTimeScale) { }

	[Extension]
	public static TweenerCore<Color, Color, ColorOptions> Fade(Image target, float endValue, float duration, TweenCallback action = null, bool animation = true) { }

	[Extension]
	public static TweenerCore<Color, Color, ColorOptions> Fade(Graphic target, float endValue, float duration, TweenCallback action = null, bool animation = true) { }

	[Extension]
	public static TweenerCore<Single, Single, FloatOptions> Fade(CanvasGroup target, float endValue, float duration, TweenCallback action = null, bool animation = true) { }

	[Extension]
	public static TweenerCore<Single, Single, FloatOptions> Float(Material target, float endValue, string property, float duration, TweenCallback action = null, bool animation = true) { }

	public static TweenerCore<Single, Single, FloatOptions> Float(DOGetter<Single> getter, DOSetter<Single> setter, float endValue, float duration, TweenCallback action = null, bool animation = true) { }

	[Extension]
	public static bool IsTweenActive(Tween tween) { }

	[Extension]
	public static TweenerCore<Vector3, Vector3, VectorOptions> LocalMove(Transform target, Vector3 endValue, float duration, TweenCallback action = null, bool animation = true) { }

	[Extension]
	public static TweenerCore<Vector3, Vector3, VectorOptions> LocalMoveY(Transform target, float endValue, float duration, TweenCallback action = null, bool animation = true) { }

	[Extension]
	public static TweenerCore<Quaternion, Vector3, QuaternionOptions> LocalRotate(Transform target, Vector3 endValue, float duration, RotateMode mode = 0, TweenCallback action = null, bool animation = true) { }

	[Extension]
	public static TweenerCore<Vector3, Vector3, VectorOptions> Move(Transform target, Vector3 endValue, float duration, TweenCallback action = null, bool animation = true) { }

	[Extension]
	public static TweenerCore<Quaternion, Vector3, QuaternionOptions> Rotate(Transform target, Vector3 endValue, float duration, RotateMode mode = 0, TweenCallback action = null, bool animation = true) { }

	[Extension]
	public static TweenerCore<Vector3, Vector3, VectorOptions> Scale(Transform target, Vector3 endValue, float duration, TweenCallback action = null, bool animation = true) { }

	[Extension]
	public static TweenerCore<Vector3, Vector3, VectorOptions> Scale(Transform target, float endValue, float duration, TweenCallback action = null, bool animation = true) { }

	[Extension]
	public static TweenerCore<Vector3, Vector3[], Vector3ArrayOptions> ShakePosition(Transform target, float duration, float strength = 1, int vibrato = 10, float randomness = 90, TweenCallback action = null, bool ignoreZAxis = true, bool fadeOut = true, bool animation = true) { }

	[Extension]
	public static TweenerCore<Vector3, Vector3[], Vector3ArrayOptions> ShakeRotation(Transform target, float duration, float strength = 90, int vibrato = 10, float randomness = 90, bool fadeOut = true, bool ignoreZAxis = false, TweenCallback action = null, bool animation = true) { }

	[Extension]
	public static void TryKill(Tween tween) { }

	[Extension]
	public static TweenerCore<Single, Single, FloatOptions> Value(Slider target, float endValue, float duration, TweenCallback action = null, bool animation = true) { }

}

