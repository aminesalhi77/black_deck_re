using System.Collections.Generic;

namespace BlackDeck;

public interface IConfigLuckyBoard
{
	IReadOnlyList<int> BestRewardSlots { get; }
}
