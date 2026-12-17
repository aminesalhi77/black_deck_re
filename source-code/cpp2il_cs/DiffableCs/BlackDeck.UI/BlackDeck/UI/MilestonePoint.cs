namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public abstract class MilestonePoint : GameItem
{
	[CompilerGenerated]
	private struct <ClaimProcess>d__23 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public MilestonePoint <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		[Nullable(0)]
		private Awaiter<IReadOnlyList<IDataModelItem>> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[SerializeField]
	protected GameObject normalState; //Field offset: 0x158
	[SerializeField]
	protected GameObject activeState; //Field offset: 0x160
	[SerializeField]
	protected GameObject notificationState; //Field offset: 0x168
	[SerializeField]
	[Space]
	protected GameObject checkIcon; //Field offset: 0x170
	[SerializeField]
	[Space]
	protected TMP_Text countText; //Field offset: 0x178
	protected IDataModelMission missionData; //Field offset: 0x180
	protected IReadOnlyList<IDataModelItem> rewards; //Field offset: 0x188
	protected bool isActiveState; //Field offset: 0x190
	protected UniTask claimReward; //Field offset: 0x198
	private IFeatureMissions _featureMissions; //Field offset: 0x1A8
	private IFeatureRewards _featureRewards; //Field offset: 0x1B0
	private string _spriteIcon; //Field offset: 0x1B8

	protected MilestonePoint() { }

	[AsyncStateMachine(typeof(<ClaimProcess>d__23))]
	protected UniTask ClaimProcess(CancellationToken token) { }

	protected virtual string GetCardSkinItemPoolTag() { }

	protected override int GetCountValue() { }

	public override void OnButtonTap() { }

	public virtual void OnCreate() { }

	protected override void RewardInfoButtonClick(CardInfoPage page = -1) { }

	private void SetActiveState(bool active) { }

	private void SetCheckState(bool checkOn) { }

	protected override void SetCountValue(int value) { }

	private void SetReward(IDataModelItem reward) { }

	public void Setup(IDataModelMission missionDataModel) { }

	public void Setup(IDataModelMission missionDataModel, string spriteIcon) { }

	private void SetupMilestone(IDataModelMission missionDataModel) { }

}

