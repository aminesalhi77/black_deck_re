namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class TrophyRoadRewardItem : GameItem
{
	[CompilerGenerated]
	private struct <ClaimProcess>d__13 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public TrophyRoadRewardItem <>4__this; //Field offset: 0x18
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
	[SerializeField]
	private ParticleSystem particleSystem; //Field offset: 0x178
	private IConfigLiveOpsEvent _config; //Field offset: 0x180
	private int _index; //Field offset: 0x188
	private IDataModelMission _missionData; //Field offset: 0x190
	private UniTask _claimReward; //Field offset: 0x198
	private IFeatureTrophyRoad _featureTrophyRoad; //Field offset: 0x1A8

	public TrophyRoadRewardItem() { }

	[AsyncStateMachine(typeof(<ClaimProcess>d__13))]
	private UniTask ClaimProcess(CancellationToken token) { }

	public override void OnButtonTap() { }

	public virtual void OnCreate() { }

	public void Setup(IConfigLiveOpsEvent configTrophyRoad, int index, IDataModelMission mission) { }

}

