namespace BlackDeck.UI;

public class CardClassBackground : BaseElement
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		public CardClassType type; //Field offset: 0x10

		public <>c__DisplayClass2_0() { }

		internal bool <Setup>b__0(CardClasMaterial m) { }

	}

	internal class CardClasMaterial
	{
		public CardClassType type; //Field offset: 0x10
		[Nullable(1)]
		public Material material; //Field offset: 0x18

		public CardClasMaterial() { }

	}

	[Nullable(1)]
	[SerializeField]
	private Image backgroundImage; //Field offset: 0x30
	[Nullable(1)]
	[SerializeField]
	private List<CardClasMaterial> materails; //Field offset: 0x38

	public CardClassBackground() { }

	public void Setup(CardClassType type) { }

}

