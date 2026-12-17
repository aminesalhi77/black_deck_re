namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class ArtifactsBlock : BaseElement
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass9_0
	{
		[Nullable(0)]
		public ItemSlot slot; //Field offset: 0x10

		public <>c__DisplayClass9_0() { }

		[NullableContext(0)]
		internal bool <OnItemTap>b__0(Slot s) { }

	}

	[SerializeField]
	private ItemSlotsPanel itemSlotsPanel; //Field offset: 0x30
	[SerializeField]
	private CardStatsPanel cardStatsPanel; //Field offset: 0x38
	private IDeckCard _deckCard; //Field offset: 0x40

	public ItemSlotsPanel ItemSlotsPanel
	{
		 get { } //Length: 8
	}

	public ArtifactsBlock() { }

	public ItemSlotsPanel get_ItemSlotsPanel() { }

	private void OnItemTap(ItemSlot slot) { }

	public void Refresh() { }

	public virtual void ResetElement() { }

	public void SetSelectSlot(EquipmentSlot slot) { }

	public void Setup(IDeckCard deckCard, bool isEmptyTapped) { }

}

