namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class XPBoostPopUp : BaseWindow
{
	[CompilerGenerated]
	private struct <Purchase>d__20 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public XPBoostPopUp <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		[Nullable(0)]
		private Awaiter<IReadOnlyList<IDataModelItem>> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private const string _packId = "XPBoost_1Day"; //Field offset: 0x0
	[SerializeField]
	private TextMeshProUGUI _descriptionText; //Field offset: 0x118
	[SerializeField]
	private TextMeshProUGUI _buyButtonText; //Field offset: 0x120
	[SerializeField]
	private TextMeshProUGUI _xpBoostStateText; //Field offset: 0x128
	[SerializeField]
	private TextMeshProUGUI _timerText; //Field offset: 0x130
	[SerializeField]
	private TimerBarUI _timer; //Field offset: 0x138
	[SerializeField]
	private GameObject _timerPanel; //Field offset: 0x140
	[SerializeField]
	private DefaultButton _buyButton; //Field offset: 0x148
	private IXPBoostFeature _xpBoostFeature; //Field offset: 0x150
	private IFeatureTimer _featureTimer; //Field offset: 0x158
	private IFeatureShopPacks _featureShopPacks; //Field offset: 0x160
	private UniTask _purchaseTask; //Field offset: 0x168

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public XPBoostPopUp() { }

	private void BuyXPBoostOnClick() { }

	public virtual WindowType get_WindowType() { }

	private void OnCompletePurchase() { }

	public virtual void OnCreate() { }

	private void OnDisable() { }

	private void OnEnable() { }

	protected virtual void OnOpen() { }

	private void OnResourceChanged(IEventBase eventBase) { }

	[AsyncStateMachine(typeof(<Purchase>d__20))]
	private UniTask Purchase(CancellationToken token) { }

	protected virtual void ResetWindow() { }

	private void StateChangedHandler(bool isActive) { }

	private void TimerUpdatedHandler() { }

	private void UpdatePrice() { }

}

