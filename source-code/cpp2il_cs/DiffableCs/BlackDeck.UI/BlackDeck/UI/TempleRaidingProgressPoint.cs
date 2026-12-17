namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class TempleRaidingProgressPoint : PoolElement
{
	[SerializeField]
	private LootItem lootItem; //Field offset: 0x50
	[SerializeField]
	private GameObject completeState; //Field offset: 0x58
	[SerializeField]
	private GameObject activeState; //Field offset: 0x60

	public TempleRaidingProgressPoint() { }

	public override void OnButtonClick() { }

	public void Setup(TempleRaidingProgressPointData data, bool isPremium = false) { }

}

