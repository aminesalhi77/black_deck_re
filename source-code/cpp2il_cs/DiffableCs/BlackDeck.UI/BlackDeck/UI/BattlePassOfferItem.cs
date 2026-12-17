namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class BattlePassOfferItem : BaseElement
{
	[SerializeField]
	private float spacing; //Field offset: 0x30
	[SerializeField]
	private OfferItem itemView; //Field offset: 0x38
	[SerializeField]
	private TMP_Text purchaseText; //Field offset: 0x40
	[SerializeField]
	private RectTransform levelsParent; //Field offset: 0x48
	[SerializeField]
	private DownloadImage levelIcon; //Field offset: 0x50
	[SerializeField]
	private Vector2 iconSize; //Field offset: 0x58
	[SerializeField]
	private float offset; //Field offset: 0x60
	private IFeatureBattlePass _featureBattlePass; //Field offset: 0x68
	private IDataModelItem _item; //Field offset: 0x70
	private readonly List<ImageElement> _levelsElements; //Field offset: 0x78

	public BattlePassOfferItem() { }

	public virtual void OnCreate() { }

	public void OnTap() { }

	public virtual void ResetElement() { }

	public void Setup(IDataModelItem item) { }

}

