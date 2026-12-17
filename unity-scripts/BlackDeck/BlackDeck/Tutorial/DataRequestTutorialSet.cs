using System.Collections.Generic;

namespace BlackDeck.Tutorial;

public sealed class DataRequestTutorialSet : BaseRequest<DataRequestTutorialSet, DataResultTutorialSet>
{
	public Dictionary<string, bool> Values;
}
