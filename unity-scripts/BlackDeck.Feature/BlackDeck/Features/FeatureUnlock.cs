namespace BlackDeck.Features;

public class FeatureUnlock : FeatureBase, IFeatureUnlock, IFeature
{
	private ILocalization _localization;

	public override void OnInitialized()
	{
	}

	public string GetLabel(ConfigEnums.LockFeature feature)
	{
		return null;
	}

	public string GetDescription(ConfigEnums.LockFeature feature)
	{
		return null;
	}

	public string GetPopUpTag(ConfigEnums.LockFeature feature)
	{
		return null;
	}

	public string GetSpriteName(ConfigEnums.LockFeature feature)
	{
		return null;
	}

	public void OnWindowShown(ConfigEnums.LockFeature feature)
	{
	}
}
