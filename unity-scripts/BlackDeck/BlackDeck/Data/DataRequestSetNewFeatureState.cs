using Newtonsoft.Json;

namespace BlackDeck.Data;

public sealed class DataRequestSetNewFeatureState : BaseRequest<DataRequestSetNewFeatureState, DataResultSetNewFeatureState>
{
	public ConfigEnums.LockFeature Feature;

	public bool NewState;

	[JsonConstructor]
	public DataRequestSetNewFeatureState()
	{
	}

	public DataRequestSetNewFeatureState(ConfigEnums.LockFeature feature, bool newState)
	{
	}
}
