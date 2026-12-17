using System;

namespace BlackDeck.Data;

public class DataRequestUpdateShopPacks : BaseRequest<DataRequestUpdateShopPacks, DataResultUpdateShopPacks>
{
	public DateTime Time { get; }

	public DataRequestUpdateShopPacks(DateTime time)
	{
	}
}
