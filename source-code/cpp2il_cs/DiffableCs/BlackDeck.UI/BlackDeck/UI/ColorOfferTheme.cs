namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class ColorOfferTheme : BaseOfferTheme
{
	[SerializeField]
	private TMP_Text titleText; //Field offset: 0x50
	[SerializeField]
	private TMP_Text descriptionText; //Field offset: 0x58
	[SerializeField]
	private GameObject descriptionPanel; //Field offset: 0x60
	[SerializeField]
	private RectTransform topSpace; //Field offset: 0x68
	[SerializeField]
	private GameObject colorState; //Field offset: 0x70
	[SerializeField]
	private GameObject gradientState; //Field offset: 0x78
	[SerializeField]
	private Image colorImage; //Field offset: 0x80
	[SerializeField]
	private UIGradient gradientImage; //Field offset: 0x88
	[SerializeField]
	private GameObject line1OneState; //Field offset: 0x90
	[SerializeField]
	private GameObject line1TwoState; //Field offset: 0x98
	[SerializeField]
	private GameObject line2State; //Field offset: 0xA0
	[SerializeField]
	private GameObject line3State; //Field offset: 0xA8
	[SerializeField]
	private ColorOfferBigItem line1OneItem; //Field offset: 0xB0
	[SerializeField]
	private ColorOfferBigItem[] line1TwoItems; //Field offset: 0xB8
	[SerializeField]
	private ColorLineReward line2Reward; //Field offset: 0xC0
	[SerializeField]
	private ColorLineReward line3Reward; //Field offset: 0xC8
	[SerializeField]
	private GameObject labelFlashOfferMask; //Field offset: 0xD0
	[SerializeField]
	private GameObject bodyFlashOfferMask; //Field offset: 0xD8
	[SerializeField]
	private float line1OfferHeight; //Field offset: 0xE0
	[SerializeField]
	private float line2OfferHeight; //Field offset: 0xE4
	[SerializeField]
	private float line3OfferHeight; //Field offset: 0xE8
	[SerializeField]
	private float line2And3OfferHeight; //Field offset: 0xEC
	[SerializeField]
	private float defaultTopSpaceHeight; //Field offset: 0xF0
	[SerializeField]
	private float line2And3TopSpaceHeight; //Field offset: 0xF4
	private bool _isLine2State; //Field offset: 0xF8
	private bool _isLine3State; //Field offset: 0xF9
	private bool _isLine1BigState; //Field offset: 0xFA
	private bool _isLine2BigState; //Field offset: 0xFB
	private IReadOnlyList<IDataModelItem> _rewards; //Field offset: 0x100

	public float Line1OfferHeight
	{
		 get { } //Length: 8
	}

	public float Line2And3OfferHeight
	{
		 get { } //Length: 8
	}

	public float Line2OfferHeight
	{
		 get { } //Length: 8
	}

	public float Line3OfferHeight
	{
		 get { } //Length: 8
	}

	public ColorOfferTheme() { }

	public virtual void EnableFlashOfferComponents(bool isEnable) { }

	public float get_Line1OfferHeight() { }

	public float get_Line2And3OfferHeight() { }

	public float get_Line2OfferHeight() { }

	public float get_Line3OfferHeight() { }

	public void GetLineCounts(IOfferConfig config, IReadOnlyList<IDataModelItem> rewards, out int count1, out int count2, out int count3) { }

	public virtual float GetOfferHeight(string description) { }

	public virtual void ResetElement() { }

	public virtual void SetRewards(IReadOnlyList<IDataModelItem> rewards) { }

	protected virtual void SetupConfig() { }

}

