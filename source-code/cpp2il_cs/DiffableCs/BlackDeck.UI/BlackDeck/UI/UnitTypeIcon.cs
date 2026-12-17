namespace BlackDeck.UI;

public class UnitTypeIcon : MonoBehaviour
{
	internal class UnitTypeState
	{
		public CardTypes type; //Field offset: 0x10
		[Nullable(1)]
		public GameObject state; //Field offset: 0x18

		public UnitTypeState() { }

	}

	[Nullable(1)]
	[SerializeField]
	private UnitTypeState[] unitTypeStates; //Field offset: 0x20

	public UnitTypeIcon() { }

	public void Setup(CardTypes type) { }

	[NullableContext(1)]
	public void Setup(IDeckCard deckCard) { }

}

