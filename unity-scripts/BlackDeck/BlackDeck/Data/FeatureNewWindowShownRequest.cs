using Newtonsoft.Json;

namespace BlackDeck.Data;

public sealed class FeatureNewWindowShownRequest : BaseRequest<FeatureNewWindowShownRequest, FeatureNewWindowShownRequestResult>
{
	public ConfigEnums.LockFeature Feature;

	[JsonConstructor]
	public FeatureNewWindowShownRequest()
	{
	}

	public FeatureNewWindowShownRequest(ConfigEnums.LockFeature feature)
	{
	}
}
