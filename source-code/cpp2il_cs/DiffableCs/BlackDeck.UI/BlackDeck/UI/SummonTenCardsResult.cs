namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class SummonTenCardsResult : SummonCardsResultBase
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<SummonRotateCard, Boolean> <>9__33_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <OnOpenSummonCard>b__33_0(SummonRotateCard c) { }

	}

	[CompilerGenerated]
	private struct <ShowCardsAsync>d__29 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public SummonTenCardsResult <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		private Awaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[NullableContext(0)]
	private enum State
	{
		Hide = 0,
		ShowCards = 1,
		Skip = 2,
		ShowUI = 3,
	}

	[SerializeField]
	private CanvasGroup uiCanvasGroup; //Field offset: 0x48
	[SerializeField]
	private TopPanel topPanel; //Field offset: 0x50
	[SerializeField]
	private List<SummonRotateCard> summonCards; //Field offset: 0x58
	[SerializeField]
	private GameObject summonButtonState; //Field offset: 0x60
	[SerializeField]
	private SummonButton summonButton; //Field offset: 0x68
	[SerializeField]
	private float showDelay; //Field offset: 0x70
	[SerializeField]
	private float fadeDuration; //Field offset: 0x74
	private State _state; //Field offset: 0x78
	[CompilerGenerated]
	private Action OnShowCards; //Field offset: 0x80
	[CompilerGenerated]
	private Action OnShowUI; //Field offset: 0x88

	public event Action OnShowCards
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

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

	public SummonTenCardsResult() { }

	[CompilerGenerated]
	public void add_OnShowCards(Action value) { }

	[CompilerGenerated]
	public void add_OnShowUI(Action value) { }

	public virtual SummonButton get_AdSummonButton() { }

	public virtual float get_FadeDuration() { }

	public virtual float get_ShowDelay() { }

	public virtual SummonButton get_SummonButton() { }

	public virtual void Hide(bool isFast = false) { }

	public virtual void OnCreate() { }

	private void OnOpenSummonCard() { }

	[NullableContext(2)]
	private void OnTapSummonCard(IConfigCard configCard) { }

	private void OpenCards() { }

	private void PlaySound(bool isLegendary) { }

	[CompilerGenerated]
	public void remove_OnShowCards(Action value) { }

	[CompilerGenerated]
	public void remove_OnShowUI(Action value) { }

	public virtual void ResetElement() { }

	public virtual void Setup(string chipCurrency, IReadOnlyList<ISummonItem> summonItems, SummonButton otherSummonButton, SummonButton otherAdSummonButton, bool isForceChip) { }

	public virtual void Show() { }

	[AsyncStateMachine(typeof(<ShowCardsAsync>d__29))]
	private UniTask ShowCardsAsync(CancellationToken token) { }

	private void ShowCardsNow() { }

	private void ShowUI() { }

	public virtual void Skip() { }

}

