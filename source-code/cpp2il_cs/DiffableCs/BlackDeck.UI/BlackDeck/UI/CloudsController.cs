namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class CloudsController : BaseElement
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass17_0
	{
		[Nullable(0)]
		public CloudsController <>4__this; //Field offset: 0x10
		[Nullable(0)]
		public CloudElement cloud; //Field offset: 0x18
		[Nullable(0)]
		public Sequence sequence; //Field offset: 0x20

		public <>c__DisplayClass17_0() { }

		internal void <CreateMoveTween>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass19_0
	{
		[Nullable(0)]
		public CloudElement cloud; //Field offset: 0x10

		public <>c__DisplayClass19_0() { }

		[NullableContext(0)]
		internal bool <CloudAnimComplete>b__0(CloudElement c) { }

	}

	[CompilerGenerated]
	private struct <PlayCircleAnim>d__15 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public CloudsController <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		[Nullable(0)]
		private Awaiter<Boolean> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[SerializeField]
	private float minSpeed; //Field offset: 0x30
	[SerializeField]
	private float maxSpeed; //Field offset: 0x34
	[SerializeField]
	[Space]
	private float minStartDelay; //Field offset: 0x38
	[SerializeField]
	private float maxStartDelay; //Field offset: 0x3C
	[SerializeField]
	[Space]
	private float minScale; //Field offset: 0x40
	[SerializeField]
	private float maxScale; //Field offset: 0x44
	[SerializeField]
	[Space]
	private int moveLines; //Field offset: 0x48
	private readonly List<Tween> _tweens; //Field offset: 0x50
	private readonly List<CloudElement> _clouds; //Field offset: 0x58
	private readonly List<Single> _moveLinesPool; //Field offset: 0x60
	private readonly IGameRandom _random; //Field offset: 0x68
	private bool _isActive; //Field offset: 0x70

	public CloudsController() { }

	[CompilerGenerated]
	private bool <PlayCircleAnim>b__15_0() { }

	private void CloudAnimComplete(CloudElement cloud, Tween tween) { }

	private Tween CreateMoveTween(CloudElement cloud) { }

	private float GetRandomY() { }

	private void OnDisable() { }

	private void OnEnable() { }

	[AsyncStateMachine(typeof(<PlayCircleAnim>d__15))]
	private UniTask PlayCircleAnim(CancellationToken token) { }

	private void Prewarm() { }

	public virtual void ResetElement() { }

}

