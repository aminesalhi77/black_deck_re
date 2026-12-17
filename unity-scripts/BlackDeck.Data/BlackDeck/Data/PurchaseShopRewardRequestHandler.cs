using System;
using System.Collections.Generic;

namespace BlackDeck.Data;

internal class PurchaseShopRewardRequestHandler : DataHandlerBase<PurchaseShopRewardRequest, PurchaseShopRewardRequestResult>
{
	protected override bool HandleRequest(PurchaseShopRewardRequest request, IDataRequestContext context)
	{
		return false;
	}

	private void CheckPacksStock(IConfigShopPack config, PurchaseShopRewardRequest request, IDataRequestContext context)
	{
	}

	private static DateTime DateTimeFindNextDay(DayOfWeek value, DateTime startTime)
	{
		return default;
	}

	private static DateTime GetNextMonthly(DateTime startTime)
	{
		return default;
	}

	private bool IsStamina(IDataModelItem dataModelItem)
	{
		return false;
	}

	private IEnumerable<IDataModelItem> GetLoot(PurchaseShopRewardRequest request, IDataRequestContext context, IConfigShopPack config)
	{
		return null;
	}

	private IEnumerable<DataModelItem> GenerateLoot(IGameItemGroup gameItemGroup, IConfig config, int amount, int rank, IGameRandom random)
	{
		return null;
	}
}
