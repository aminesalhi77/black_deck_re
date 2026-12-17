using System.Collections.Generic;

namespace BlackDeck.Data;

public sealed class DataRequestLuckyBoardSpinResult : BaseResult
{
	public IReadOnlyList<IDataModelItem> Reward { get; set; }
}
