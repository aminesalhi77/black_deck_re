namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
public class DataFeatureGuildShop : DataFeatureBase
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		[Nullable(0)]
		public string slotId; //Field offset: 0x10

		public <>c__DisplayClass2_0() { }

		[NullableContext(0)]
		internal bool <UpdateSlotLoot>b__0(IConfigGuildShopSlot slot) { }

	}

	private Dictionary<String, IReadOnlyList`1<IDataModelItem>> _slotByLootCache; //Field offset: 0x20

	public DataFeatureGuildShop() { }

	public IReadOnlyList<IDataModelItem> GetSlotLootById(string slotId, IGameRandom random = null) { }

	public void UpdateSlotLoot(string slotId, IGameRandom random = null) { }

}

