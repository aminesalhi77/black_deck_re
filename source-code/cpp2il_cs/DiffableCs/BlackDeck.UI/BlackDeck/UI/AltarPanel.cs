namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class AltarPanel : PoolElement
{
	private const float FadeDuration = 0.3; //Field offset: 0x0
	[SerializeField]
	private GodCard godCard; //Field offset: 0x50
	[SerializeField]
	private GameObject disabledState; //Field offset: 0x58
	[SerializeField]
	private CanvasGroup canvasGroup; //Field offset: 0x60
	[SerializeField]
	private TMP_Text nameText; //Field offset: 0x68
	[SerializeField]
	private TMP_Text discriptionText; //Field offset: 0x70
	[SerializeField]
	private Image bgImage; //Field offset: 0x78
	[SerializeField]
	private GameObject infoPanel; //Field offset: 0x80
	[SerializeField]
	private GameObject emptyState; //Field offset: 0x88
	private Tween _canvasGroupTween; //Field offset: 0x90
	private IFeatureCardInfo _featureCardInfo; //Field offset: 0x98
	private IFeatureCardCollection _featureCardCollection; //Field offset: 0xA0
	[CompilerGenerated]
	private int <Index>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	private bool <IsEmptyState>k__BackingField; //Field offset: 0xAC

	public GodCard GodCard
	{
		 get { } //Length: 8
	}

	public private int Index
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private bool IsEmptyState
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 12
	}

	public AltarPanel() { }

	public GodCard get_GodCard() { }

	[CompilerGenerated]
	public int get_Index() { }

	[CompilerGenerated]
	public bool get_IsEmptyState() { }

	public virtual void OnCreate() { }

	private void OnDisabledState(CardDisabledState state) { }

	public virtual void ResetElement() { }

	[CompilerGenerated]
	private void set_Index(int value) { }

	[CompilerGenerated]
	private void set_IsEmptyState(bool value) { }

	public void SetHide(bool isHide) { }

	public void Setup(ICardBase cardData, int index) { }

	public void SetupEmpty() { }

	private void SetupState() { }

	private void StopAnimations() { }

}

