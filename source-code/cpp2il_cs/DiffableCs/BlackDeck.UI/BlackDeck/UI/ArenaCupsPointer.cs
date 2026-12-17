namespace BlackDeck.UI;

internal class ArenaCupsPointer : BaseElement
{
	[Nullable(1)]
	[SerializeField]
	private TMP_Text cupsText; //Field offset: 0x30

	public ArenaCupsPointer() { }

	internal void SetCups(int cups) { }

}

