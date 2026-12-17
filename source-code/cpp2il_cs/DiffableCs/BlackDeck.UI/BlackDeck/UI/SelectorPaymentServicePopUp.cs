namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class SelectorPaymentServicePopUp : BaseWindowWithData<SelectorPaymentServicePopUpData>, IAnalyticsWindow
{
	[NullableContext(0)]
	internal enum PaymentService
	{
		None = 0,
		Internal = 1,
		External = 2,
		Cancel = 3,
	}

	[SerializeField]
	private LootItem bonusLootItem; //Field offset: 0x120
	[CompilerGenerated]
	private PaymentService <SelectPaymentService>k__BackingField; //Field offset: 0x128

	public override IReadOnlyDictionary<String, Object> ScreenShowAnalytics
	{
		 get { } //Length: 468
	}

	public private PaymentService SelectPaymentService
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public SelectorPaymentServicePopUp() { }

	public override IReadOnlyDictionary<String, Object> get_ScreenShowAnalytics() { }

	[CompilerGenerated]
	public PaymentService get_SelectPaymentService() { }

	public virtual WindowType get_WindowType() { }

	public virtual void Hide(bool animated = true) { }

	protected virtual void OnOpen() { }

	public void OnSelectExternalPaymentService() { }

	public void OnSelectInternalPaymentService() { }

	public void Reset() { }

	[CompilerGenerated]
	private void set_SelectPaymentService(PaymentService value) { }

}

