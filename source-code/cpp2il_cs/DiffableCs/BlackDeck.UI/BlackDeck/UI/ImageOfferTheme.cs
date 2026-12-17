namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class ImageOfferTheme : BaseOfferTheme
{
	[SerializeField]
	private TMP_Text titleText; //Field offset: 0x50
	[SerializeField]
	private Image headerBackImage; //Field offset: 0x58
	[SerializeField]
	private DownloadImage backImage; //Field offset: 0x60
	[SerializeField]
	private TMP_Text descriptionText; //Field offset: 0x68
	[SerializeField]
	private Transform rewardsRoot; //Field offset: 0x70
	[SerializeField]
	private GridLayoutGroup rewardGrid; //Field offset: 0x78
	[SerializeField]
	private Transform rewardTransform; //Field offset: 0x80
	[SerializeField]
	private GameObject labelFlashOfferFrameMask; //Field offset: 0x88
	[SerializeField]
	private GameObject bodyFlashOfferFrameMask; //Field offset: 0x90
	[SerializeField]
	[Space]
	private float offerHeight; //Field offset: 0x98
	[SerializeField]
	private float rewardScaleOne; //Field offset: 0x9C
	[SerializeField]
	private float rewardScaleTwo; //Field offset: 0xA0
	[SerializeField]
	private float rewardScaleThree; //Field offset: 0xA4
	[SerializeField]
	private float rewardScaleOther; //Field offset: 0xA8
	[SerializeField]
	[Space]
	private Sprite[] headerSprites; //Field offset: 0xB0
	private readonly List<OfferItem> _rewards; //Field offset: 0xB8

	public IReadOnlyList<OfferItem> Rewards
	{
		 get { } //Length: 8
	}

	public ImageOfferTheme() { }

	[CompilerGenerated]
	[NullableContext(0)]
	private bool <SetupConfig>b__18_0(Sprite s) { }

	public virtual void EnableFlashOfferComponents(bool isEnable) { }

	public IReadOnlyList<OfferItem> get_Rewards() { }

	public virtual float GetOfferHeight(string description) { }

	public virtual void ResetElement() { }

	public virtual void SetRewards(IReadOnlyList<IDataModelItem> rewards) { }

	protected virtual void SetupConfig() { }

}

