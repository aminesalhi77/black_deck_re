namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class BattlePassBuyLevelsPopUp : BaseWindow
{
	[CompilerGenerated]
	private struct <SendRequest>d__13 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public DataBattlePassExpPurchaseRequest request; //Field offset: 0x18
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<DataBattlePassExpPurchaseRequest> <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private const string priceFormat = "<sprite name=Gem> {0}"; //Field offset: 0x0
	[SerializeField]
	private TMP_Text priceLevelText; //Field offset: 0x118
	[SerializeField]
	private TMP_Text price5LevelsText; //Field offset: 0x120
	[SerializeField]
	private TMP_Text price10LevelsText; //Field offset: 0x128
	private UniTask _buyLevelsTask; //Field offset: 0x130
	private IConfigLiveOpsEvent _config; //Field offset: 0x140

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public BattlePassBuyLevelsPopUp() { }

	public void Buy10Levels() { }

	public void Buy5Levels() { }

	public void BuyLevel() { }

	private void BuyLevels(int price, int levelsCount) { }

	public virtual WindowType get_WindowType() { }

	public virtual void OnCreate() { }

	[AsyncStateMachine(typeof(<SendRequest>d__13))]
	private UniTask SendRequest(DataBattlePassExpPurchaseRequest request) { }

}

