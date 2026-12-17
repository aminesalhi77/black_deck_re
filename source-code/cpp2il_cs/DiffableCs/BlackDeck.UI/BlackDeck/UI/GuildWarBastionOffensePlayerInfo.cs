namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class GuildWarBastionOffensePlayerInfo : GuildWarBastionBasePlayerInfo
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<NetworkGuildWarAction, Int32> <>9__21_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal int <ClaimEmptySlotAsync>b__21_0(NetworkGuildWarAction a) { }

	}

	[CompilerGenerated]
	private struct <ClaimEmptySlotAsync>d__21 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public GuildWarBastionOffensePlayerInfo <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		private Awaiter<IReadOnlyList<NetworkGuildWarAction>> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <OpenPreBattleWindow>d__26 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public GuildWarBastionOffensePlayerInfo <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		private Awaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[SerializeField]
	[Space]
	private GameObject grayBackState; //Field offset: 0xE0
	[SerializeField]
	private GameObject violetBackState; //Field offset: 0xE8
	[SerializeField]
	private GameObject yellowBackState; //Field offset: 0xF0
	[SerializeField]
	[Space]
	private TMP_Text emptyInfoText; //Field offset: 0xF8
	[SerializeField]
	[Space]
	private TMP_Text skullText; //Field offset: 0x100
	[SerializeField]
	private TMP_Text pointsText; //Field offset: 0x108
	[SerializeField]
	private TMP_Text statusText; //Field offset: 0x110
	[SerializeField]
	private Image winImage; //Field offset: 0x118
	[SerializeField]
	private Image lockImage; //Field offset: 0x120
	[SerializeField]
	private GameObject inFightState; //Field offset: 0x128
	private bool _isBastionClose; //Field offset: 0x130
	private int _position; //Field offset: 0x134
	private string _warId; //Field offset: 0x138
	private UniTask _emptyClaimTask; //Field offset: 0x140

	public GuildWarBastionOffensePlayerInfo() { }

	private void AttackButtonAction() { }

	[AsyncStateMachine(typeof(<ClaimEmptySlotAsync>d__21))]
	private UniTask ClaimEmptySlotAsync(CancellationToken token) { }

	private void CollectedSlotButtonAction() { }

	private void EmptySlotButtonAction() { }

	private void InFightButtonAction() { }

	public void OpenPlayerInfoOnClick() { }

	[AsyncStateMachine(typeof(<OpenPreBattleWindow>d__26))]
	private UniTask OpenPreBattleWindow(CancellationToken token) { }

	public virtual void ResetElement() { }

	public void SetupEmpty(string warId, bool isBastionClose, int position) { }

	public void SetupEmptyCollected(int attackPoints) { }

	private void SetupPointsText(IGuildWarBastionInfo bastionInfo) { }

	public void SetupUser(IGuildWarBastionInfo bastionInfo, int position, bool isDefenderAlive, bool isInFight) { }

	public void SetupUser(NetworkGuildWarChampion champion, bool isBastionClose, int position, int deckIndex) { }

	private void ShowBastionCloseInfo(bool isChampion) { }

	private void VictoryButtonAction() { }

}

