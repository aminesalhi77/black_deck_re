using System;
using BlackDeck.UI;

namespace BlackDeck;

public interface IFeatureTransitionTooltips : IFeature
{
	void SetTransitionTooltipsWindows(ITransitionTooltipsWindow window, ConfigEnums.ResourceType? resourceType, MissionTrigger? missionTrigger, string equipmentSet, string places, IConfigCard card, string shopCategory, string convertCategory, string? softCurrency, IConfigCardSkin? configCardSkin);

	void CheckStatistics(ConfigEnums.ResourceType? resourceType);

	void Go(string target, string param = null);

	void OpenGuildFeatureWindow<T>(string poolTag, WindowData data = null, Func<IBaseWindow, bool>? condition = null) where T : notnull, IBaseWindow;
}
