using System.Collections.Generic;

namespace BlackDeck;

public sealed class RemoveNewBadgeLettersRequestResult : BaseResult
{
	public List<IDataModelLetter> NewBadgeChange;
}
