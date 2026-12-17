using System.Collections.Generic;

namespace BlackDeck;

public sealed class DataResultArenaBattleComplete : BaseResult
{
	public List<IDataModelItem> Reward;

	public bool RefreshEnemies;
}
