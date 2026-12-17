using BlackDeck.Tutorial;

namespace BlackDeck.Data;

internal class DataHandlerTutorialSet : DataHandlerBase<DataRequestTutorialSet, DataResultTutorialSet>
{
	protected override bool HandleRequest(DataRequestTutorialSet request, IDataRequestContext context)
	{
		return false;
	}
}
