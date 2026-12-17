namespace BlackDeck;

public sealed class DataResultArenaBattleComplete : BaseResult
{
	[Nullable(1)]
	public List<IDataModelItem> Reward; //Field offset: 0x18
	public bool RefreshEnemies; //Field offset: 0x20

	public DataResultArenaBattleComplete() { }

}

