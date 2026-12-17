using System.Collections.Generic;

namespace BlackDeck;

public sealed class DataResultLiveOpsEndedPopup : BaseResult
{
	public IReadOnlyList<IDataModelItem> Rewards;

	public IReadOnlyList<IDataModelCard> Cards;
}
