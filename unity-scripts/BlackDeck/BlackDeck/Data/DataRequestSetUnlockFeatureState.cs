using Newtonsoft.Json;

namespace BlackDeck.Data;

public sealed class DataRequestSetUnlockFeatureState : BaseRequest<DataRequestSetUnlockFeatureState, DataResultSetUnlockFeatureState>
{
	public ConfigEnums.UnlockFeature Feature;

	public bool IsUnlocked;

	[JsonConstructor]
	public DataRequestSetUnlockFeatureState()
	{
	}

	public DataRequestSetUnlockFeatureState(ConfigEnums.UnlockFeature feature, bool isUnlocked)
	{
	}
}
