using System.Collections.Generic;

namespace BlackDeck;

public interface IConfigSummon
{
	IReadOnlyList<IDataSummonPanelConfig> SummonPanelConfigs { get; }

	IReadOnlyList<IDataSummonPanel> SummonPanels { get; }

	void InitSummonPanelConfigs(IDataSummonPanel summonPanel, IDataSummonPanelConfig summonPanelConfig, IModuleConfigCards configCards);

	IDataSummonEvent GetSummonEvent(string id);

	IEnumerable<ConfigEnums.SummonRarityType> GetGuaranteedSummonRarity(string summonType);
}
