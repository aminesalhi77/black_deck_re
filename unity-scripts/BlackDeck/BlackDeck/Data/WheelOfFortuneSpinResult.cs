using System.Collections.Generic;

namespace BlackDeck.Data;

public sealed class WheelOfFortuneSpinResult : BaseResult
{
	public int RewardId { get; set; }

	public IReadOnlyList<IDataModelItem> Reward { get; set; }
}
