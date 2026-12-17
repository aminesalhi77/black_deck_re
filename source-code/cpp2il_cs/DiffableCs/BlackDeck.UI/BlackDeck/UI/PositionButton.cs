namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class PositionButton : BaseElement
{
	[CompilerGenerated]
	private struct <OpenBastionNextDefensePopUpAsync>d__18 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public PositionButton <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		[Nullable(0)]
		public GuildWarBastionWindowData windowData; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private IReadOnlyList<IGuildWarBastionInfo> <bastionInfos>5__2; //Field offset: 0x30
		private Awaiter <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <OpenBastionPopUpAsync>d__17 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public PositionButton <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		[Nullable(0)]
		public GuildWarBastionWindowData windowData; //Field offset: 0x28
		private bool <isOffense>5__2; //Field offset: 0x30
		private bool <isCurrentWar>5__3; //Field offset: 0x31
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private IReadOnlyList<IGuildWarBastionInfo> <bastionInfos>5__4; //Field offset: 0x38
		private Awaiter <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[SerializeField]
	private PositionInfo positionInfo; //Field offset: 0x30
	[SerializeField]
	private GameObject normalState; //Field offset: 0x38
	[SerializeField]
	private GameObject destroyedState; //Field offset: 0x40
	[SerializeField]
	private TutorialCastlePositionItem tutorialItem; //Field offset: 0x48
	private GuildWarPosition _warPosition; //Field offset: 0x50
	private bool _isLockState; //Field offset: 0x54
	private IFeatureGuildWar _featureGuildWar; //Field offset: 0x58
	private IFeatureGuilds _featureGuilds; //Field offset: 0x60
	private string _attackerGuildId; //Field offset: 0x68
	private string _warId; //Field offset: 0x70
	private bool _isWar; //Field offset: 0x78

	public bool IsDestroyed
	{
		 get { } //Length: 28
	}

	public PositionButton() { }

	public bool get_IsDestroyed() { }

	public virtual void OnCreate() { }

	public void OnPositionTap() { }

	[AsyncStateMachine(typeof(<OpenBastionNextDefensePopUpAsync>d__18))]
	private UniTask OpenBastionNextDefensePopUpAsync(GuildWarBastionWindowData windowData, CancellationToken token) { }

	[AsyncStateMachine(typeof(<OpenBastionPopUpAsync>d__17))]
	private UniTask OpenBastionPopUpAsync(GuildWarBastionWindowData windowData, CancellationToken token) { }

	public virtual void ResetElement() { }

	public void Setup(string attackerGuildId, GuildWarPosition warPosition, IEnumerable<NetworkGuildWarChampion> champions, IEnumerable<NetworkGuildWarAction> actions, bool isCheckLock, string warId) { }

}

