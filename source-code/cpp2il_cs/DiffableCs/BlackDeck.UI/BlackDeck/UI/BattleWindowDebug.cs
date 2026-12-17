namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class BattleWindowDebug : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<IBattleMoveResult, BigNumber> <>9__26_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<IBattleCard, BigNumber> <>9__26_1; //Field offset: 0x10
		[Nullable(0)]
		public static Func<IBattleCard, BigNumber> <>9__26_2; //Field offset: 0x18
		[Nullable(0)]
		public static Func<IBattleCard, BigNumber> <>9__29_0; //Field offset: 0x20
		[Nullable(0)]
		public static Func<IBattleCard, BigNumber> <>9__29_1; //Field offset: 0x28

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal BigNumber <UpdateBalanceInfoItems>b__29_0(IBattleCard card) { }

		[NullableContext(0)]
		internal BigNumber <UpdateBalanceInfoItems>b__29_1(IBattleCard card) { }

		[NullableContext(0)]
		internal BigNumber <UpdateMoveInfoItems>b__26_0(IBattleMoveResult x) { }

		[NullableContext(0)]
		internal BigNumber <UpdateMoveInfoItems>b__26_1(IBattleCard card) { }

		[NullableContext(0)]
		internal BigNumber <UpdateMoveInfoItems>b__26_2(IBattleCard card) { }

	}

	[Header("Move info")]
	[SerializeField]
	private GameObject _moveInfoDebug; //Field offset: 0x20
	[SerializeField]
	private GameObject _powersInfoDebug; //Field offset: 0x28
	[SerializeField]
	private BattleDebugMoveInfoItem moveInfoItemOriginal; //Field offset: 0x30
	[SerializeField]
	private GameObject _moveResultsRoot; //Field offset: 0x38
	[SerializeField]
	private Transform _moveItemsRoot; //Field offset: 0x40
	[SerializeField]
	private Button _showMovesBtn; //Field offset: 0x48
	[SerializeField]
	private TextMeshProUGUI _powerText; //Field offset: 0x50
	[SerializeField]
	private TextMeshProUGUI _totalPowerText; //Field offset: 0x58
	[Header("Balance Info")]
	[SerializeField]
	private GameObject _balanceInfoDebug; //Field offset: 0x60
	[SerializeField]
	private BattleDebugBalanceInfoItem _balanceInfoItemOriginal; //Field offset: 0x68
	[SerializeField]
	private Transform _cardsBalanceRoot; //Field offset: 0x70
	[SerializeField]
	private TextMeshProUGUI _cardsbalanceText; //Field offset: 0x78
	[Header("Turn Base")]
	[SerializeField]
	private GameObject _turnBaseDebug; //Field offset: 0x80
	[SerializeField]
	private Button _continueButton; //Field offset: 0x88
	private IFeatureBattle _battleLogic; //Field offset: 0x90
	private bool _isSubscribed; //Field offset: 0x98

	public BattleWindowDebug() { }

	private void BattleTurnStartedHandler() { }

	private void CheckBattleTurnSubscribe() { }

	public void Clear() { }

	public void ClearBalanceInfoDebug() { }

	public void ClearMoveInfoDebug() { }

	public void ClearTurnBasedDebug() { }

	private void ContinueBattleTurnClickHandler() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void SetMoveInfoDebug(bool isMoveInfoDebug) { }

	public void SetPowersInfoDebug(bool isPowersInfoDebug) { }

	public void SetupBalanceInfoDebug() { }

	public void SetupTurnBaseDebug() { }

	private void ShowMovesClickHandler() { }

	private void Start() { }

	private void UpdateBalanceInfoItems() { }

	private void UpdateMoveInfoItems() { }

	private void UpdatePowersInfo() { }

}

