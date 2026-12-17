using System;

namespace BlackDeck;

public interface IDataModelShopPack
{
	string? Id { get; }

	bool IsCanShow { get; }

	bool InCoolDown { get; }

	DateTime GetUpdateTime { get; }

	int CountBuys { get; }

	bool IsNeedShowAlert();
}
