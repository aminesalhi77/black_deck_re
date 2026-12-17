namespace BlackDeck;

[NullableContext(1)]
public interface IGameItemGroup
{

	public string GroupID
	{
		 get { } //Length: 0
	}

	public LootGroupType GroupType
	{
		 get { } //Length: 0
	}

	public bool IsFragmentSummonGroup
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IGameItemWeight> Items
	{
		 get { } //Length: 0
	}

	public string get_GroupID() { }

	public LootGroupType get_GroupType() { }

	public bool get_IsFragmentSummonGroup() { }

	public IReadOnlyList<IGameItemWeight> get_Items() { }

	public IEnumerable<IDataLootConfig> GetLootItems(IGameRandom random, int groupRandValue = -1) { }

	public bool IsContainsCardSkin(string cardSkinId) { }

}

