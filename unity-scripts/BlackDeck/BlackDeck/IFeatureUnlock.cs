namespace BlackDeck;

public interface IFeatureUnlock : IFeature
{
	string GetLabel(ConfigEnums.LockFeature feature);

	string GetDescription(ConfigEnums.LockFeature feature);

	string GetPopUpTag(ConfigEnums.LockFeature feature);

	string GetSpriteName(ConfigEnums.LockFeature feature);

	void OnWindowShown(ConfigEnums.LockFeature feature);
}
