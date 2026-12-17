namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class OfferPopUp : BaseWindowWithData<OfferPopUpWindowData>, IAnalyticsWindow
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<IDataSegment, Boolean> <>9__14_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<IDataSegment, String> <>9__14_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal bool <BlackDeck.Analytics.IAnalyticsWindow.get_ScreenShowAnalytics>b__14_0(IDataSegment s) { }

		[NullableContext(0)]
		internal string <BlackDeck.Analytics.IAnalyticsWindow.get_ScreenShowAnalytics>b__14_1(IDataSegment s) { }

	}

	[CompilerGenerated]
	private struct <FullCloseFlashOfferWarningCallback>d__11 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public OfferPopUp <>4__this; //Field offset: 0x28
		private Awaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[SerializeField]
	private OfferDynamicPanel offerDynamicPanel; //Field offset: 0x120
	private IOfferConfig _config; //Field offset: 0x128
	private IFeatureOffers _featureOffers; //Field offset: 0x130

	private override IReadOnlyDictionary<String, Object> BlackDeck.Analytics.IAnalyticsWindow.ScreenShowAnalytics
	{
		private get { } //Length: 2744
	}

	[Nullable(2)]
	public string OfferId
	{
		[NullableContext(2)]
		 get { } //Length: 172
	}

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public OfferPopUp() { }

	[CompilerGenerated]
	[DebuggerHidden]
	private void <>n__0(bool animated) { }

	private override IReadOnlyDictionary<String, Object> BlackDeck.Analytics.IAnalyticsWindow.get_ScreenShowAnalytics() { }

	[AsyncStateMachine(typeof(<FullCloseFlashOfferWarningCallback>d__11))]
	private void FullCloseFlashOfferWarningCallback() { }

	[NullableContext(2)]
	public string get_OfferId() { }

	public virtual WindowType get_WindowType() { }

	public virtual void Hide(bool animated = true) { }

	private void OnCloseOffer() { }

	public virtual void OnCreate() { }

	protected virtual void OnOpen() { }

	protected virtual void ResetWindow() { }

}

