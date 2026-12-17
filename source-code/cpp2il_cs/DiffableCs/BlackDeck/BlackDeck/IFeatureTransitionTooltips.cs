namespace BlackDeck;

[NullableContext(1)]
public interface IFeatureTransitionTooltips : IFeature
{

	public void CheckStatistics(Nullable<ResourceType> resourceType) { }

	public void Go(string target, string param = null) { }

	public void OpenGuildFeatureWindow(string poolTag, WindowData data = null, Func<IBaseWindow, Boolean> condition = null) { }

	public void SetTransitionTooltipsWindows(ITransitionTooltipsWindow window, Nullable<ResourceType> resourceType, Nullable<MissionTrigger> missionTrigger, string equipmentSet, string places, IConfigCard card, string shopCategory, string convertCategory, string softCurrency, IConfigCardSkin configCardSkin) { }

}

