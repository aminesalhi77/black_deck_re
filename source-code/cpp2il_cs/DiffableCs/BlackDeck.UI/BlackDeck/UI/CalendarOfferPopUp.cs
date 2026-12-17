namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class CalendarOfferPopUp : BaseWindowWithData<OfferPopUpWindowData>, IAnalyticsWindow
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<CalendarDayPanel, Boolean> <>9__20_0; //Field offset: 0x8
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<IDataSegment, Boolean> <>9__24_0; //Field offset: 0x10
		[Nullable(0)]
		public static Func<IDataSegment, String> <>9__24_1; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal bool <BlackDeck.Analytics.IAnalyticsWindow.get_ScreenShowAnalytics>b__24_0(IDataSegment s) { }

		[NullableContext(0)]
		internal string <BlackDeck.Analytics.IAnalyticsWindow.get_ScreenShowAnalytics>b__24_1(IDataSegment s) { }

		[NullableContext(0)]
		internal bool <OnCloseTap>b__20_0(CalendarDayPanel d) { }

	}

	[CompilerGenerated]
	private sealed class <SetupCoroutine>d__18 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		[Nullable(0)]
		private object <>2__current; //Field offset: 0x18
		[Nullable(0)]
		public CalendarOfferPopUp <>4__this; //Field offset: 0x20

		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 8
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 8
		}

		[DebuggerHidden]
		public <SetupCoroutine>d__18(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[SerializeField]
	private TMP_Text titleText; //Field offset: 0x120
	[SerializeField]
	private ScrollRect scroll; //Field offset: 0x128
	[SerializeField]
	private Transform daysRoot; //Field offset: 0x130
	[SerializeField]
	private GameObject timerState; //Field offset: 0x138
	[SerializeField]
	private TimerBarUI timerBar; //Field offset: 0x140
	private IFeatureOffers _featureOffers; //Field offset: 0x148
	private IFeatureTimer _featureTimer; //Field offset: 0x150
	private IDataOfferActive _progress; //Field offset: 0x158
	private SourceType _source; //Field offset: 0x160
	private IOfferConfig _config; //Field offset: 0x168
	private int _activeIndex; //Field offset: 0x170
	private readonly List<CalendarDayPanel> _dayPanels; //Field offset: 0x178
	private CalendarDayPanel _activeDayPanel; //Field offset: 0x180
	private bool _isTimerState; //Field offset: 0x188

	private override IReadOnlyDictionary<String, Object> BlackDeck.Analytics.IAnalyticsWindow.ScreenShowAnalytics
	{
		private get { } //Length: 2736
	}

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public CalendarOfferPopUp() { }

	private override IReadOnlyDictionary<String, Object> BlackDeck.Analytics.IAnalyticsWindow.get_ScreenShowAnalytics() { }

	public virtual WindowType get_WindowType() { }

	public virtual void OnBack() { }

	public void OnCloseTap() { }

	protected virtual void OnOpen() { }

	protected virtual void ResetWindow() { }

	[IteratorStateMachine(typeof(<SetupCoroutine>d__18))]
	private IEnumerator SetupCoroutine() { }

	private void ShowReward(string offerId, IReadOnlyList<IDataModelItem> rewards) { }

	private void TimerUpdatedHandler() { }

}

