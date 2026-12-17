using System.Collections.Generic;

namespace BlackDeck.Tutorial;

public class DataRequestTutorialCheatComplete : BaseRequest<DataRequestTutorialCheatComplete, DataResultTutorialCheatComplete>
{
	public List<string> CompleteTutorials;

	public List<string> UnCompleteTutorials;
}
