using System.Collections.Generic;

namespace BlackDeck;

public interface IConfigActivityRewards
{
	IReadOnlyList<IActivityRewardConfig> Rewards { get; }
}
