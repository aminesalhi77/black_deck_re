using System.Collections.Generic;

namespace BlackDeck.Data;

public sealed class DataRequestGodsSummon : BaseRequest<DataRequestGodsSummon, DataResultGodsSummon>
{
	public int Amount;

	public ConfigEnums.ResourceType Resource;

	public int Price;

	public List<string> TopPowerIds;

	public bool IsTutorial;

	public bool IsTest;

	public override string OperationId => null;
}
