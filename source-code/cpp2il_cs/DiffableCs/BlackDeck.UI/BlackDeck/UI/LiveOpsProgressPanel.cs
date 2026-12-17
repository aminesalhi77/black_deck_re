namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class LiveOpsProgressPanel : BaseElement
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<IDataModelMission, Int32> <>9__4_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<IDataModelMission, Boolean> <>9__4_1; //Field offset: 0x10
		[Nullable(0)]
		public static Func<IDataModelMission, Boolean> <>9__4_2; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal int <Setup>b__4_0(IDataModelMission m) { }

		[NullableContext(0)]
		internal bool <Setup>b__4_1(IDataModelMission milestone) { }

		[NullableContext(0)]
		internal bool <Setup>b__4_2(IDataModelMission milestone) { }

	}

	[CompilerGenerated]
	private struct <ScrollTo>d__7 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public CancellationToken token; //Field offset: 0x18
		public int milestoneIndex; //Field offset: 0x20
		[Nullable(0)]
		public LiveOpsProgressPanel <>4__this; //Field offset: 0x28
		private Awaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[SerializeField]
	protected EffectScroll scrollRect; //Field offset: 0x30
	[SerializeField]
	protected LiveOpsDynamicGrid milestonesGrid; //Field offset: 0x38
	[SerializeField]
	[Space]
	protected Slider progressSlider; //Field offset: 0x40
	private Vector2 _lastScreenSize; //Field offset: 0x48

	public LiveOpsProgressPanel() { }

	public void Refresh(IReadOnlyList<IDataModelMission> missions) { }

	public virtual void ResetElement() { }

	[AsyncStateMachine(typeof(<ScrollTo>d__7))]
	private UniTask ScrollTo(int milestoneIndex, CancellationToken token) { }

	public void Setup(IReadOnlyList<IDataModelMission> missions, string liveOpsPointsIconId) { }

	private void Update() { }

}

