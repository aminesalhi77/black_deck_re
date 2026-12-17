namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class PanelCardRarity : BaseElement
{
	[Nullable(0)]
	internal class PanelCardRarityState
	{
		public RarityType rarity; //Field offset: 0x10
		public GameObject rarityState; //Field offset: 0x18
		public GameObject foilState; //Field offset: 0x20
		[HideInInspector]
		public bool isFoilState; //Field offset: 0x28

		public PanelCardRarityState() { }

	}

	[SerializeField]
	[Space]
	private GameObject frame; //Field offset: 0x30
	[SerializeField]
	[Space]
	private Image frameImage; //Field offset: 0x38
	[SerializeField]
	[Space]
	private GameObject labelPanel; //Field offset: 0x40
	[SerializeField]
	[Space]
	private TMP_Text labelText; //Field offset: 0x48
	[SerializeField]
	[Space]
	private RectTransform labelMainRect; //Field offset: 0x50
	[SerializeField]
	private RectTransform labelBackgroundRect; //Field offset: 0x58
	[SerializeField]
	private RectTransform labelRect; //Field offset: 0x60
	[SerializeField]
	[Space]
	private Image labelBackground; //Field offset: 0x68
	[SerializeField]
	[Space]
	private PanelCardRarityState[] rarityStates; //Field offset: 0x70
	private Nullable<RarityType> _rarity; //Field offset: 0x78
	private Nullable<EquipmentRarity> _equipmentRarity; //Field offset: 0x80

	public GameObject GetFrame
	{
		 get { } //Length: 8
	}

	public PanelCardRarity() { }

	public GameObject get_GetFrame() { }

	public virtual void OnCreate() { }

	public void OnInfoClick() { }

	public virtual void ResetElement() { }

	private void SetFrame(RarityType rarity, bool isFoil = false) { }

	public void Setup(IDeckCard deckCard) { }

	public void Setup(RarityType rarity, bool isFoil = false) { }

	public void SetupFrameColor(Color color) { }

	private void UpdateLabelSize() { }

}

