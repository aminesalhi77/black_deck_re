using System.Collections.Generic;

namespace BlackDeck;

public interface IFragmentSummonConfig
{
	IReadOnlyList<IFragmentSummonCardConfig> FragmentSummon { get; }

	IReadOnlyList<int> RanksList { get; }

	string UniversalShardSources { get; }

	IFragmentSummonCardConfig Get(string cardId);
}
