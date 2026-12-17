namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class ActivityRewardsPopUp : AnimationTopBarBaseWindow<WindowData>
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass15_0
	{
		[Nullable(0)]
		public ActivityRewardsPopUp <>4__this; //Field offset: 0x10
		public int i; //Field offset: 0x18

		public <>c__DisplayClass15_0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass15_1
	{
		[Nullable(0)]
		public DailyRewardItem item; //Field offset: 0x10
		[Nullable(0)]
		public <>c__DisplayClass15_0 CS$<>8__locals1; //Field offset: 0x18

		public <>c__DisplayClass15_1() { }

		internal void <UpdateAdBubble>b__0() { }

	}

	[CompilerGenerated]
	private struct <ClaimReward>d__21 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public ActivityRewardsPopUp <>4__this; //Field offset: 0x18
		[Nullable(0)]
		public IDataModelItem item; //Field offset: 0x20
		public CancellationToken token; //Field offset: 0x28
		[Nullable(0)]
		private Awaiter<IReadOnlyList<IDataModelItem>> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GetRewardNow>d__22 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public ActivityRewardsPopUp <>4__this; //Field offset: 0x18
		[Nullable(0)]
		public RectTransform rectTransform; //Field offset: 0x20
		public int index; //Field offset: 0x28
		[Nullable(0)]
		private Awaiter<Boolean> <>u__1; //Field offset: 0x30
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		private Awaiter<IReadOnlyList<IDataModelItem>> <>u__2; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[SerializeField]
	private TMP_Text timerText; //Field offset: 0x140
	[SerializeField]
	private TMP_Text resetText; //Field offset: 0x148
	[SerializeField]
	private Transform rewardsRoot; //Field offset: 0x150
	private IFeatureRewards _featureRewards; //Field offset: 0x158
	private IFeatureAdRewards _featureAdRewards; //Field offset: 0x160
	private readonly List<DailyRewardItem> _rewards; //Field offset: 0x168
	private TimeSpan _nextTime; //Field offset: 0x170
	private UniTask _claim; //Field offset: 0x178

	public virtual bool IsDataCanBeNull
	{
		 get { } //Length: 8
	}

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public ActivityRewardsPopUp() { }

	[CompilerGenerated]
	private void <UpdateRewards>b__14_0(IDataModelItem r) { }

	[AsyncStateMachine(typeof(<ClaimReward>d__21))]
	private UniTask ClaimReward(IDataModelItem item, CancellationToken token) { }

	public virtual bool get_IsDataCanBeNull() { }

	public virtual WindowType get_WindowType() { }

	private int GetRewardIndex(IDataModelItem item) { }

	[AsyncStateMachine(typeof(<GetRewardNow>d__22))]
	private UniTask GetRewardNow(RectTransform rectTransform, int index) { }

	protected virtual void OnOpen() { }

	protected virtual void ResetWindow() { }

	private void ShowReward(IReadOnlyList<IDataModelItem> items) { }

	private void Update() { }

	private void UpdateAdBubble() { }

	private void UpdateRewards() { }

	private void UpdateTimer() { }

	private void UpdateTopPanel() { }

}

