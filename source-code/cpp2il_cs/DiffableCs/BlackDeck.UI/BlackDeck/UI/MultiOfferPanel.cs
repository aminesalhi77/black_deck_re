namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class MultiOfferPanel : BaseOfferPanel
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass20_0
	{
		public int factionIndex; //Field offset: 0x10
		public int attackTypeIndex; //Field offset: 0x14

		public <>c__DisplayClass20_0() { }

		internal void <OnSelectAttributesTapAsync>b__0(ChangeMultiSelectIndexRequest r) { }

	}

	[CompilerGenerated]
	private struct <OnSelectAttributesTapAsync>d__20 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public int factionIndex; //Field offset: 0x18
		public int attackTypeIndex; //Field offset: 0x1C
		public CancellationToken token; //Field offset: 0x20
		[Nullable(0)]
		public MultiOfferPanel <>4__this; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<ChangeMultiSelectIndexRequest> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private Action OnCloseOffer; //Field offset: 0xB8
	[SerializeField]
	private OfferPanel offerPanel; //Field offset: 0xC0
	[SerializeField]
	private GameObject timerState; //Field offset: 0xC8
	[SerializeField]
	private TimerBarUI timerBar; //Field offset: 0xD0
	[SerializeField]
	private GameObject inStockState; //Field offset: 0xD8
	[SerializeField]
	private TMP_Text inStockText; //Field offset: 0xE0
	private FractionType _fractionType; //Field offset: 0xE8
	private IEventTime _eventTime; //Field offset: 0xF0
	private SelectAttributesPopUp _selectAttributesPopUp; //Field offset: 0xF8
	private IFeatureTimer _featureTimer; //Field offset: 0x100

	public event Action OnCloseOffer
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	public MultiOfferPanel() { }

	[CompilerGenerated]
	public void add_OnCloseOffer(Action value) { }

	public void OnPurchaseTap() { }

	private void OnSelectAttributesTap(int attackTypeIndex, int factionIndex) { }

	[AsyncStateMachine(typeof(<OnSelectAttributesTapAsync>d__20))]
	private UniTask OnSelectAttributesTapAsync(int attackTypeIndex, int factionIndex, CancellationToken token) { }

	public virtual void Refresh() { }

	[CompilerGenerated]
	public void remove_OnCloseOffer(Action value) { }

	public virtual void ResetElement() { }

	private void ResetSelectAttributesPopUp() { }

	public virtual void Setup(IDataOfferActive progress, SourceType source) { }

	private void UpdateInfo() { }

	private void UpdateTimer() { }

}

