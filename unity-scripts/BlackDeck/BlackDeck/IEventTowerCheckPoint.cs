using System.Collections.Generic;

namespace BlackDeck;

public interface IEventTowerCheckPoint
{
	int FromFloor { get; }

	int ToFloor { get; }

	int CagedUnitLevel { get; }

	int MonolithHealProgress { get; }

	int MonolithHealFinal { get; }

	int MonolithBuff { get; }

	int MonolithFire { get; }

	int MonolithPoison { get; }

	IReadOnlyList<IDataLootConfig> GoldReward { get; }

	IReadOnlyList<IDataLootConfig> ChestReward { get; }

	IReadOnlyList<IDataLootConfig> ChestFinalReward { get; }

	IReadOnlyList<IDataLootConfig> CheckPointReward { get; }
}
