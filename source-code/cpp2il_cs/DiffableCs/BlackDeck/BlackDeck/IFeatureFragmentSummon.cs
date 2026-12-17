namespace BlackDeck;

[NullableContext(1)]
public interface IFeatureFragmentSummon : IFeature
{

	public event Action<IConfigCard> OnFragmentSummon
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	[CompilerGenerated]
	public void add_OnFragmentSummon(Action<IConfigCard> value) { }

	public int GetAlerts() { }

	public IReadOnlyList<IFragmentSummonCardConfig> GetAvailableIdsCardConfigs() { }

	public IConfigCard GetCardConfig(string gameItemId) { }

	public string GetCardId(string gameItemId) { }

	public string GetPriceString(IConfigCard configCard, string format, bool highlightDeficit) { }

	public int GetShardCount(string cardId) { }

	public string GetShardId(string cardId) { }

	public int GetShardPrice(string cardId) { }

	public bool IsCardLimit(string cardId) { }

	[CompilerGenerated]
	public void remove_OnFragmentSummon(Action<IConfigCard> value) { }

	public void Summon(string cardId) { }

	public void Transition(string cardId) { }

}

