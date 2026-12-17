namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public abstract class SummonCardsResultBase : BaseElement
{
	private bool _isForceChip; //Field offset: 0x30
	[CompilerGenerated]
	private Action OnBack; //Field offset: 0x38
	[CompilerGenerated]
	private bool <IsButtonHide>k__BackingField; //Field offset: 0x40

	public event Action OnBack
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	[Nullable(2)]
	public abstract SummonButton AdSummonButton
	{
		[NullableContext(2)]
		 get { } //Length: 0
	}

	public abstract float FadeDuration
	{
		 get { } //Length: 0
	}

	public bool IsButtonHide
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	public abstract float ShowDelay
	{
		 get { } //Length: 0
	}

	public abstract SummonButton SummonButton
	{
		 get { } //Length: 0
	}

	protected SummonCardsResultBase() { }

	[CompilerGenerated]
	public void add_OnBack(Action value) { }

	[NullableContext(2)]
	public abstract SummonButton get_AdSummonButton() { }

	public abstract float get_FadeDuration() { }

	[CompilerGenerated]
	public bool get_IsButtonHide() { }

	public abstract float get_ShowDelay() { }

	public abstract SummonButton get_SummonButton() { }

	public abstract void Hide(bool isFast = false) { }

	public void OnBackTap() { }

	public void OnSummonAdButtonTap() { }

	public void OnSummonButtonTap() { }

	[CompilerGenerated]
	public void remove_OnBack(Action value) { }

	[CompilerGenerated]
	protected void set_IsButtonHide(bool value) { }

	public override void Setup(string chipCurrency, IReadOnlyList<ISummonItem> summonItems, SummonButton otherSummonButton, SummonButton otherAdSummonButton, bool isForceChip) { }

	public abstract void Show() { }

	public abstract void Skip() { }

}

