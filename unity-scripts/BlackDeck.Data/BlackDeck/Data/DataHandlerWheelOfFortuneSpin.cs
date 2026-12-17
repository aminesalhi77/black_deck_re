using System.Collections.Generic;

namespace BlackDeck.Data;

internal class DataHandlerWheelOfFortuneSpin : DataHandlerBase<DataRequestWheelOfFortuneSpin, WheelOfFortuneSpinResult>
{
	protected override bool HandleRequest(DataRequestWheelOfFortuneSpin request, IDataRequestContext context)
	{
		return false;
	}

	private int GetRandomReward(IReadOnlyList<IConfigWheelOfFortuneItem> rewardsConfig, IGameRandom random)
	{
		return 0;
	}
}
