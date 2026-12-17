namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class SummonButton : BaseElement
{
	[NullableContext(0)]
	internal enum ColorEnum
	{
		Yellow = 0,
		Green = 2,
		Blue = 4,
		Gray = 6,
	}

	public const string SkipTicketPrice = "skip_ticket"; //Field offset: 0x0
	public const string AdRewardPrice = "ad_reward"; //Field offset: 0x0
	[SerializeField]
	private TMP_Text nameText; //Field offset: 0x30
	[SerializeField]
	private TMP_Text priceText; //Field offset: 0x38
	[SerializeField]
	private Image adRewardIcon; //Field offset: 0x40
	[SerializeField]
	private Image adSkipTicketIcon; //Field offset: 0x48
	[SerializeField]
	private DefaultButton button; //Field offset: 0x50
	[SerializeField]
	private UnityEvent onClickForceChip; //Field offset: 0x58
	[SerializeField]
	[Space]
	private GameObject lightFX; //Field offset: 0x60
	[SerializeField]
	private List<Image> buttonImage; //Field offset: 0x68
	[SerializeField]
	private List<Sprite> colors; //Field offset: 0x70
	private bool _isAvailableAdRewardState; //Field offset: 0x78
	private bool _isChip; //Field offset: 0x79
	private string _nameStr; //Field offset: 0x80
	private string _priceStr; //Field offset: 0x88
	private bool _isSetColor; //Field offset: 0x90
	private ColorEnum _color; //Field offset: 0x94
	private bool _isSetLight; //Field offset: 0x98
	private bool _isLight; //Field offset: 0x99
	private UnityEvent _onClick; //Field offset: 0xA0
	private UnityEvent _onClickForceChip; //Field offset: 0xA8

	public ColorEnum ButtonColor
	{
		 get { } //Length: 8
	}

	public bool IsChip
	{
		 get { } //Length: 8
	}

	public UnityEvent OnClick
	{
		 get { } //Length: 8
	}

	public UnityEvent OnClickForceChip
	{
		 get { } //Length: 8
	}

	public SummonButton() { }

	public ColorEnum get_ButtonColor() { }

	public bool get_IsChip() { }

	public UnityEvent get_OnClick() { }

	public UnityEvent get_OnClickForceChip() { }

	public virtual void OnCreate() { }

	public virtual void ResetElement() { }

	public void SetColor(ColorEnum color) { }

	public void SetLight(bool state) { }

	public void Setup(bool isChip, string nameStr, string priceStr = "") { }

	public void Setup(SummonButton otherButton) { }

}

