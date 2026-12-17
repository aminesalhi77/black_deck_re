namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class SummonOneCardResult : SummonCardsResultBase
{
	[CompilerGenerated]
	private struct <ShowAsync>d__33 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public SummonOneCardResult <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		private Awaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[SerializeField]
	private CanvasGroup uiCanvasGroup; //Field offset: 0x48
	[SerializeField]
	private TopPanel topPanel; //Field offset: 0x50
	[SerializeField]
	private SummonCardUI summonCard; //Field offset: 0x58
	[SerializeField]
	private SummonButton summonOneButton1; //Field offset: 0x60
	[SerializeField]
	private SummonButton summonOneButtonAd; //Field offset: 0x68
	[SerializeField]
	private SummonButton summonTwoButton; //Field offset: 0x70
	[SerializeField]
	private SummonButton summonTwoAdButton; //Field offset: 0x78
	[SerializeField]
	private GameObject oneButtonState; //Field offset: 0x80
	[SerializeField]
	private GameObject twoButtonsState; //Field offset: 0x88
	[SerializeField]
	private GameObject oneButton1State; //Field offset: 0x90
	[SerializeField]
	private GameObject oneButtonAdState; //Field offset: 0x98
	[SerializeField]
	private float showDelay; //Field offset: 0xA0
	[SerializeField]
	private float fadeDuration; //Field offset: 0xA4
	private bool _isShow; //Field offset: 0xA8
	private SummonCardItem _summonCardItem; //Field offset: 0xB0
	private SummonButton _summonButton; //Field offset: 0xB8
	private SummonButton _adSummonButton; //Field offset: 0xC0
	[CompilerGenerated]
	private Action OnShowUI; //Field offset: 0xC8

	public event Action OnShowUI
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	public virtual SummonButton AdSummonButton
	{
		 get { } //Length: 8
	}

	public virtual float FadeDuration
	{
		 get { } //Length: 8
	}

	public virtual float ShowDelay
	{
		 get { } //Length: 8
	}

	public virtual SummonButton SummonButton
	{
		 get { } //Length: 8
	}

	public SummonOneCardResult() { }

	[CompilerGenerated]
	public void add_OnShowUI(Action value) { }

	public virtual SummonButton get_AdSummonButton() { }

	public virtual float get_FadeDuration() { }

	public virtual float get_ShowDelay() { }

	public virtual SummonButton get_SummonButton() { }

	public virtual void Hide(bool isFast = false) { }

	[CompilerGenerated]
	public void remove_OnShowUI(Action value) { }

	public virtual void ResetElement() { }

	public virtual void Setup(string chipCurrency, IReadOnlyList<ISummonItem> summonItems, SummonButton otherSummonButton, SummonButton otherAdSummonButton, bool isForceChip) { }

	public virtual void Show() { }

	[AsyncStateMachine(typeof(<ShowAsync>d__33))]
	private UniTask ShowAsync(CancellationToken token) { }

	private void ShowNow() { }

	public virtual void Skip() { }

}

