namespace BlackDeck;

[NullableContext(1)]
public interface IFragmentSummonConfig
{

	public IReadOnlyList<IFragmentSummonCardConfig> FragmentSummon
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<Int32> RanksList
	{
		 get { } //Length: 0
	}

	public string UniversalShardSources
	{
		 get { } //Length: 0
	}

	public IFragmentSummonCardConfig Get(string cardId) { }

	public IReadOnlyList<IFragmentSummonCardConfig> get_FragmentSummon() { }

	public IReadOnlyList<Int32> get_RanksList() { }

	public string get_UniversalShardSources() { }

}

