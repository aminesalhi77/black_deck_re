namespace BlackDeck.Data;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
public sealed class FeatureNewWindowShownRequest : BaseRequest<FeatureNewWindowShownRequest, FeatureNewWindowShownRequestResult>
{
	public LockFeature Feature; //Field offset: 0x48

	[JsonConstructor]
	public FeatureNewWindowShownRequest() { }

	public FeatureNewWindowShownRequest(LockFeature feature) { }

}

