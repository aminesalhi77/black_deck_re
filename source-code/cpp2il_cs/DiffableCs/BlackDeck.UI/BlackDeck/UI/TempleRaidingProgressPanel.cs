namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class TempleRaidingProgressPanel : BaseElement
{
	[CompilerGenerated]
	private sealed class <GetDataCollection>d__19 : IEnumerable<TempleRaidingProgressPointData>, IEnumerable, IEnumerator<TempleRaidingProgressPointData>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private TempleRaidingProgressPointData <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private IReadOnlyList<IConfigTempleRaidingStage> stages; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public IReadOnlyList<IConfigTempleRaidingStage> <>3__stages; //Field offset: 0x30
		[Nullable(0)]
		public TempleRaidingProgressPanel <>4__this; //Field offset: 0x38
		private int currentLevel; //Field offset: 0x40
		public int <>3__currentLevel; //Field offset: 0x44
		private int <length>5__2; //Field offset: 0x48
		private int <i>5__3; //Field offset: 0x4C

		private override TempleRaidingProgressPointData System.Collections.Generic.IEnumerator<BlackDeck.UI.TempleRaidingProgressPointData>.Current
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
		public <GetDataCollection>d__19(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<TempleRaidingProgressPointData> System.Collections.Generic.IEnumerable<BlackDeck.UI.TempleRaidingProgressPointData>.GetEnumerator() { }

		[DebuggerHidden]
		private override TempleRaidingProgressPointData System.Collections.Generic.IEnumerator<BlackDeck.UI.TempleRaidingProgressPointData>.get_Current() { }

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
	private struct <ScrollTo>d__18 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public CancellationToken token; //Field offset: 0x18
		public int milestoneIndex; //Field offset: 0x20
		[Nullable(0)]
		public TempleRaidingProgressPanel <>4__this; //Field offset: 0x28
		private Awaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[SerializeField]
	private EffectScroll scrollRect; //Field offset: 0x30
	[SerializeField]
	private TempleRaidingProgressDynamicGrid dynamicGrid; //Field offset: 0x38
	[SerializeField]
	[Space]
	private Slider progressSlider; //Field offset: 0x40
	[SerializeField]
	private TempleRaidingProgressPoint lastReward; //Field offset: 0x48
	[SerializeField]
	private RectMask2D progressBarMask; //Field offset: 0x50
	private int _currentLevel; //Field offset: 0x58
	private IConfigTempleRaiding _templeRaidingConfig; //Field offset: 0x60
	private Vector2 _lastScreenSize; //Field offset: 0x68
	private List<TempleRaidingProgressPointData> _dataList; //Field offset: 0x70
	private TempleRaidingProgressPointData _lastData; //Field offset: 0x78
	private RectTransform _progressionRect; //Field offset: 0x80
	private IFeaturePackage _featurePackage; //Field offset: 0x88

	public TempleRaidingProgressPanel() { }

	private TempleRaidingProgressPointData CreateProgressPointData(IConfigTempleRaidingStage stageConfig, int level, int currentLevel) { }

	[IteratorStateMachine(typeof(<GetDataCollection>d__19))]
	private IEnumerable<TempleRaidingProgressPointData> GetDataCollection(IReadOnlyList<IConfigTempleRaidingStage> stages, int currentLevel) { }

	private float GetProgressBarProgress() { }

	private ProgressState GetState(int stage, int currentLevel) { }

	public Tween PlayToLevel(int level) { }

	public virtual void ResetElement() { }

	[AsyncStateMachine(typeof(<ScrollTo>d__18))]
	private UniTask ScrollTo(int milestoneIndex, CancellationToken token) { }

	public void Setup(IConfigTempleRaiding templeRaidingConfig, int currentLevel) { }

	private void Update() { }

	private void UpdateProgressBar() { }

}

