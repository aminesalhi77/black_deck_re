namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public sealed class DataResultGuildBossChestClaim : BaseResult
{
	public IDataModelGuildBossChest ChestData; //Field offset: 0x18
	public IReadOnlyList<IDataModelItem> Rewards; //Field offset: 0x20

	public DataResultGuildBossChestClaim() { }

}

