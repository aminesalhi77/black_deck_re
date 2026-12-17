namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class TowerBattleCheckpointUI : BaseElement, ITowerBattleCheckpointUI
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass30_0
	{
		[Nullable(0)]
		public IBattleCard card; //Field offset: 0x10
		[Nullable(0)]
		public IBattleCardUI cardUI; //Field offset: 0x18
		[Nullable(0)]
		public TowerBattleCheckpointUI <>4__this; //Field offset: 0x20

		public <>c__DisplayClass30_0() { }

		internal void <Show>b__1() { }

	}

	[CompilerGenerated]
	private struct <Confirmed>d__36 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public TowerBattleCheckpointUI <>4__this; //Field offset: 0x18
		private Awaiter <>u__1; //Field offset: 0x20
		[Nullable(0)]
		private Awaiter<Boolean> <>u__2; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[SerializeField]
	private DefaultButton button; //Field offset: 0x30
	[SerializeField]
	[Space]
	private GameObject buttonEnableObject; //Field offset: 0x38
	[SerializeField]
	private GameObject buttonDisableObject; //Field offset: 0x40
	[SerializeField]
	[Space]
	private Canvas mainCanvas; //Field offset: 0x48
	[SerializeField]
	private CanvasGroup mainCanvasGroup; //Field offset: 0x50
	[SerializeField]
	[Space]
	private RectTransform[] positions; //Field offset: 0x58
	[SerializeField]
	[Space]
	private CanvasGroup timerCanvas; //Field offset: 0x60
	[SerializeField]
	private TMP_Text timerLabel; //Field offset: 0x68
	[SerializeField]
	private TMP_Text timerText; //Field offset: 0x70
	private IFeatureBattle _featureBattle; //Field offset: 0x78
	private IFeatureTutorial _featureTutorial; //Field offset: 0x80
	private readonly List<IBattleCard> _cards; //Field offset: 0x88
	private readonly List<IBattleCardUI> _cardsUI; //Field offset: 0x90
	private IBattleCard _selectedCard; //Field offset: 0x98
	private Tween _uiAnimation; //Field offset: 0xA0
	private Tween _uiTimer; //Field offset: 0xA8
	private readonly List<UnityAction> _actions; //Field offset: 0xB0
	private float _timer; //Field offset: 0xB8
	private bool _timerShow; //Field offset: 0xBC
	private bool _isConfirmed; //Field offset: 0xBD
	[CompilerGenerated]
	private bool <IsOpen>k__BackingField; //Field offset: 0xBE

	public private override bool IsOpen
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 12
	}

	public TowerBattleCheckpointUI() { }

	[CompilerGenerated]
	private void <Hide>g__Action|32_0() { }

	[CompilerGenerated]
	private void <Show>b__30_0() { }

	[CompilerGenerated]
	private void <Show>g__Action|31_0() { }

	[AsyncStateMachine(typeof(<Confirmed>d__36))]
	private UniTask Confirmed() { }

	[CompilerGenerated]
	public override bool get_IsOpen() { }

	private void Hide() { }

	private void HideTimer() { }

	private void OnCardClicked(IBattleCard inSelectedCard, IBattleCardUI inSelectedCardUI) { }

	public void OnConfirmedClicked() { }

	private void RandomSelection() { }

	public void Reset() { }

	[CompilerGenerated]
	private void set_IsOpen(bool value) { }

	public void Setup() { }

	public override void Show(IReadOnlyList<IDeckCard> lootCards) { }

	private void Show() { }

	private void ShowTimer() { }

	private void StopTimer() { }

	public void Update() { }

}

