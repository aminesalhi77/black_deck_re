namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class AutoEquipPanel : BaseElement
{
	[SerializeField]
	private GameObject alert; //Field offset: 0x30
	[SerializeField]
	private GameObject activeState; //Field offset: 0x38
	[SerializeField]
	private GameObject undoState; //Field offset: 0x40
	private IFeatureAutoEquipDeck _featureAutoEquipDeck; //Field offset: 0x48
	private IFeatureGodsDecks _featureGodsDecks; //Field offset: 0x50

	private bool Visibility
	{
		private set { } //Length: 104
	}

	public AutoEquipPanel() { }

	public void OnAutoEquipTapHandler(string deckId, DeckType deckType, IReadOnlyList<String> availableTags) { }

	public virtual void OnCreate() { }

	private void set_Visibility(bool value) { }

	public void UpdateAutoEquipState(bool isActive, string deckId, IReadOnlyList<String> availableTags) { }

}

