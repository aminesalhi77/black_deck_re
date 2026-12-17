namespace BlackDeck.Config;

[Extension]
[Nullable(0)]
[NullableContext(1)]
internal static class SummonConfigEditorUtils
{

	[Extension]
	internal static void EDITOR_UpdatePanels(DataSummonPanels panel, DataSummonPanelConfig config, IReadOnlyList<String> allCardConfigs) { }

	internal static List<String> GetAllCardConfigs(string rootConfigs) { }

	internal static void UpdateSummonConfig(ref ConfigLiveOpsSummon config, string rawData, string path) { }

}

