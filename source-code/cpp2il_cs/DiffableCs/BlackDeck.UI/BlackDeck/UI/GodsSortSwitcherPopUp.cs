namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class GodsSortSwitcherPopUp : BaseSwitcherPopUp<GodsSortType>
{
	[SerializeField]
	private GameObject strengthState; //Field offset: 0x80
	[SerializeField]
	private GameObject attackTypeState; //Field offset: 0x88
	[SerializeField]
	private GameObject healthState; //Field offset: 0x90

	public GodsSortSwitcherPopUp() { }

	public void Setup(bool isAltars) { }

}

