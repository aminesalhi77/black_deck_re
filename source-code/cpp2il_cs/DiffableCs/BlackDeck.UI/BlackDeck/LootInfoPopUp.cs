namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class LootInfoPopUp : InfoPopUp
{
	[SerializeField]
	private LootItem lootItem; //Field offset: 0x1B8
	[SerializeField]
	private GameObject button; //Field offset: 0x1C0

	public LootInfoPopUp() { }

	protected virtual List<GameObject> GetTapGameObjects() { }

	public void Setup(IDataModelItem loot, RectTransform rect) { }

}

