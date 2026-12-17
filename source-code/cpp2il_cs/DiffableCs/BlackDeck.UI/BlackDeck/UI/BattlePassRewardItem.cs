namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class BattlePassRewardItem : GameItem
{
	[CompilerGenerated]
	private struct <ClaimProcess>d__12 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public BattlePassRewardItem <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		private Awaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[SerializeField]
	private GameObject notification; //Field offset: 0x158
	[SerializeField]
	private GameObject claimButton; //Field offset: 0x160
	[SerializeField]
	private GameObject checkObject; //Field offset: 0x168
	[SerializeField]
	private GameObject lockObject; //Field offset: 0x170
	private IFeatureBattlePass _featureBattlePass; //Field offset: 0x178
	private IDataModelMission _mission; //Field offset: 0x180
	private int _level; //Field offset: 0x188
	private bool _isLockedByLevel; //Field offset: 0x18C
	private bool _isLockedByPass; //Field offset: 0x18D
	private UniTask _claimReward; //Field offset: 0x190

	public BattlePassRewardItem() { }

	[AsyncStateMachine(typeof(<ClaimProcess>d__12))]
	private UniTask ClaimProcess(CancellationToken token) { }

	public override void OnButtonTap() { }

	public void Setup(IDataModelMission mission, int level) { }

}

