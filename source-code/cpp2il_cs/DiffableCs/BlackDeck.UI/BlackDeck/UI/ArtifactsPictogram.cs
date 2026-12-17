namespace BlackDeck.UI;

public class ArtifactsPictogram : BaseElement
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		public Slot slotPair; //Field offset: 0x10

		public <>c__DisplayClass2_0() { }

		internal bool <Setup>b__0(IDataModelEquipment e) { }

	}

	internal class Slot
	{
		public EquipmentSlot slot; //Field offset: 0x10
		[Nullable(1)]
		public Graphic slotColor; //Field offset: 0x18

		public Slot() { }

	}

	[Nullable(1)]
	[SerializeField]
	private Slot[] slots; //Field offset: 0x30
	[SerializeField]
	private Color emptyColor; //Field offset: 0x38

	public ArtifactsPictogram() { }

	[NullableContext(1)]
	public void Setup(IDeckCard deckCard) { }

}

