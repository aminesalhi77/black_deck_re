namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public class GodsCardInfoPanelDynamicGrid : DynamicGrid<GodsCardInfoPanel, IDeckCard>
{
	[CompilerGenerated]
	private CardInfoViewMode <ViewMode>k__BackingField; //Field offset: 0x178
	private int _altarCurrentHealth; //Field offset: 0x17C

	protected virtual string ElementPoolTag
	{
		 get { } //Length: 64
	}

	public CardInfoViewMode ViewMode
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public GodsCardInfoPanelDynamicGrid() { }

	protected virtual DynamicElement<GodsCardInfoPanel, IDeckCard> CreateDynamicElement() { }

	protected virtual string get_ElementPoolTag() { }

	[CompilerGenerated]
	public CardInfoViewMode get_ViewMode() { }

	public virtual void ResetElement() { }

	[CompilerGenerated]
	public void set_ViewMode(CardInfoViewMode value) { }

	public void SetAltarCurrentHealth(int altarCurrentHealth) { }

	public void Setup(IEnumerable<IDeckCard> controllers, int maxVisibleCount, Vector2 newCellSize) { }

}

