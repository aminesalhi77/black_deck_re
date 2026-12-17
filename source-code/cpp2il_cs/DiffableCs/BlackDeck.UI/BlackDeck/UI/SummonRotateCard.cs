namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class SummonRotateCard : BaseElement
{
	[SerializeField]
	private CanvasGroup canvasGroup; //Field offset: 0x30
	[SerializeField]
	private CanvasGroup emptyState; //Field offset: 0x38
	[SerializeField]
	private CanvasGroup normalState; //Field offset: 0x40
	[SerializeField]
	private DefaultButton emptyButton; //Field offset: 0x48
	[SerializeField]
	private SummonCardUI summonCard; //Field offset: 0x50
	[SerializeField]
	private CanvasGroup legendaryBackState; //Field offset: 0x58
	[SerializeField]
	private CanvasGroup epicBackState; //Field offset: 0x60
	[SerializeField]
	private CanvasGroup rareBackState; //Field offset: 0x68
	[SerializeField]
	private GameObject legendaryState; //Field offset: 0x70
	[SerializeField]
	private GameObject epicState; //Field offset: 0x78
	[SerializeField]
	private GameObject rareState; //Field offset: 0x80
	[SerializeField]
	private float fadeDuration; //Field offset: 0x88
	[SerializeField]
	private float rotateDuration; //Field offset: 0x8C
	private ISummonItem _summonItem; //Field offset: 0x90
	[Nullable(2)]
	private IConfigCard _configCard; //Field offset: 0x98
	private Tween _animationFade; //Field offset: 0xA0
	private Tween _animationRotate; //Field offset: 0xA8
	private bool _isOpen; //Field offset: 0xB0
	[CompilerGenerated]
	private Action OnOpen; //Field offset: 0xB8
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {1, 2})]
	private Action<IConfigCard> OnTapEvent; //Field offset: 0xC0

	public event Action OnOpen
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	[Nullable(new IL2CPP_TYPE_U1[] {1, 2})]
	public event Action<IConfigCard> OnTapEvent
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	[Nullable(2)]
	public IConfigCard ConfigCard
	{
		[NullableContext(2)]
		 get { } //Length: 8
	}

	public bool IsOpen
	{
		 get { } //Length: 8
	}

	public SummonRotateCard() { }

	[CompilerGenerated]
	private void <HideBySummoningGate>b__32_0() { }

	[CompilerGenerated]
	private void <PlayOpenAnimation>b__31_0() { }

	[CompilerGenerated]
	private void <ShowBySummoningGate>b__33_0() { }

	[CompilerGenerated]
	public void add_OnOpen(Action value) { }

	[CompilerGenerated]
	public void add_OnTapEvent(Action<IConfigCard> value) { }

	[NullableContext(2)]
	public IConfigCard get_ConfigCard() { }

	public bool get_IsOpen() { }

	public void HideBySummoningGate(bool isFast) { }

	public void OnTap() { }

	public void PlayOpenAnimation() { }

	[CompilerGenerated]
	public void remove_OnOpen(Action value) { }

	[CompilerGenerated]
	public void remove_OnTapEvent(Action<IConfigCard> value) { }

	public virtual void ResetElement() { }

	public void Setup(ISummonItem summonItem) { }

	public void ShowBySummoningGate() { }

}

