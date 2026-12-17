namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class GuildWarBattleLogState : GuildWarBaseState
{
	[CompilerGenerated]
	private struct <OpenDefenseOffenseWindow>d__25 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public GuildWarBattleLogState <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		private Awaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[SerializeField]
	private GuildIconName myGuildIconName; //Field offset: 0x68
	[SerializeField]
	private GuildIconName enemyGuildIconName; //Field offset: 0x70
	[SerializeField]
	private TMP_Text myPointsText; //Field offset: 0x78
	[SerializeField]
	private TMP_Text enemyPointsText; //Field offset: 0x80
	[SerializeField]
	private GuildWarProgressPanel progressPanel; //Field offset: 0x88
	[SerializeField]
	private ChampionLabel championLabel; //Field offset: 0x90
	[SerializeField]
	private GameObject winState; //Field offset: 0x98
	[SerializeField]
	private GameObject lossState; //Field offset: 0xA0
	[SerializeField]
	private GameObject drawState; //Field offset: 0xA8
	[SerializeField]
	private GameObject attackMVPState; //Field offset: 0xB0
	[SerializeField]
	private GameObject defendMVPState; //Field offset: 0xB8
	[SerializeField]
	private GuildWarMVP attackMVP; //Field offset: 0xC0
	[SerializeField]
	private GuildWarMVP defendMVP; //Field offset: 0xC8
	[SerializeField]
	private RectTransform enemyBgTarget; //Field offset: 0xD0
	private NetworkGuildWarInfo _war; //Field offset: 0xD8

	public RectTransform EnemyBgTarget
	{
		 get { } //Length: 8
	}

	public float Progress
	{
		 get { } //Length: 44
	}

	public GuildWarBattleLogState() { }

	public RectTransform get_EnemyBgTarget() { }

	public float get_Progress() { }

	public void OnBattlefieldTap() { }

	public void OnGuildIconTap(bool isEnemy) { }

	public void OnTopWarriorsTap() { }

	public void OnWarLogTap() { }

	[AsyncStateMachine(typeof(<OpenDefenseOffenseWindow>d__25))]
	private UniTask OpenDefenseOffenseWindow(CancellationToken token) { }

	public virtual void ResetElement() { }

	protected virtual void Setup(WarTab warTab) { }

}

