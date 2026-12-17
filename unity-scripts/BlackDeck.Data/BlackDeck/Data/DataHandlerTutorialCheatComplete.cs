using BlackDeck.Tutorial;

namespace BlackDeck.Data;

internal class DataHandlerTutorialCheatComplete : DataHandlerBase<DataRequestTutorialCheatComplete, DataResultTutorialCheatComplete>
{
	protected override bool HandleRequest(DataRequestTutorialCheatComplete request, IDataRequestContext context)
	{
		return false;
	}
}
