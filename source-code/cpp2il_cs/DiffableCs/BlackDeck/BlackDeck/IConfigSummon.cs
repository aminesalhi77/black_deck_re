namespace BlackDeck;

[NullableContext(1)]
public interface IConfigSummon
{

	public IReadOnlyList<IDataSummonPanelConfig> SummonPanelConfigs
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IDataSummonPanel> SummonPanels
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IDataSummonPanelConfig> get_SummonPanelConfigs() { }

	public IReadOnlyList<IDataSummonPanel> get_SummonPanels() { }

	public IEnumerable<SummonRarityType> GetGuaranteedSummonRarity(string summonType) { }

	public IDataSummonEvent GetSummonEvent(string id) { }

	public void InitSummonPanelConfigs(IDataSummonPanel summonPanel, IDataSummonPanelConfig summonPanelConfig, IModuleConfigCards configCards) { }

}

