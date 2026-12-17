namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class TempleRaidingRandomLoot : BaseElement
{
	[SerializeField]
	private LootItem lootItem; //Field offset: 0x30

	public bool IsActive
	{
		 get { } //Length: 32
	}

	public TempleRaidingRandomLoot() { }

	public bool get_IsActive() { }

	public void Setup(IDataModelItem item) { }

	public void TakeLoot() { }

}

