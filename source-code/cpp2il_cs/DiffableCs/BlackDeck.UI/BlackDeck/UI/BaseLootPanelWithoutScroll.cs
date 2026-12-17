namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class BaseLootPanelWithoutScroll : BaseElement
{
	[Header("Base")]
	[SerializeField]
	protected RectTransform lootRect; //Field offset: 0x30
	[SerializeField]
	protected LayoutElement layoutElement; //Field offset: 0x38
	[SerializeField]
	protected float baseHeight; //Field offset: 0x40
	[SerializeField]
	protected float extraRowHeight; //Field offset: 0x44
	[SerializeField]
	protected int lootInRow; //Field offset: 0x48
	protected readonly List<LootLinePanel> _lootLinePanels; //Field offset: 0x50
	protected readonly List<LootItem> _rewards; //Field offset: 0x58

	public int LootInRow
	{
		 get { } //Length: 8
	}

	public BaseLootPanelWithoutScroll() { }

	protected float CalculateExtraHeight(int itemsCount) { }

	public int get_LootInRow() { }

	public virtual void ResetElement() { }

	protected void StartLootAnimation() { }

}

