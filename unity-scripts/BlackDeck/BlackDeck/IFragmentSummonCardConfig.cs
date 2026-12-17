namespace BlackDeck;

public interface IFragmentSummonCardConfig
{
	string CardId { get; }

	int Rank { get; }

	int ShardPrice { get; }

	string ShardSources { get; }

	bool IsEmptyShardSources { get; }

	int Limit { get; }

	int InRarityPool { get; }

	int Tradable { get; }
}
