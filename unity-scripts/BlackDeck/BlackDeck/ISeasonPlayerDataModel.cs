using System.Collections.Generic;

namespace BlackDeck;

public interface ISeasonPlayerDataModel
{
	IReadOnlyList<IDataModelLiveOps> GetActiveSeasonEvents();
}
