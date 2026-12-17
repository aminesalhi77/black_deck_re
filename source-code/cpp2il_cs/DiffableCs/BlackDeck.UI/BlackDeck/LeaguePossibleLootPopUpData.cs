namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class LeaguePossibleLootPopUpData : WindowData
{
	public Dictionary<String, ILootPackage> SpecialLoot; //Field offset: 0x10
	public ILootPackage LootPackage; //Field offset: 0x18
	public int Count; //Field offset: 0x20
	public string Description; //Field offset: 0x28

	public LeaguePossibleLootPopUpData() { }

}

