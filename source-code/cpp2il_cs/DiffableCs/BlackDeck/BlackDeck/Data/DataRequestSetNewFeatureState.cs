namespace BlackDeck.Data;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
public sealed class DataRequestSetNewFeatureState : BaseRequest<DataRequestSetNewFeatureState, DataResultSetNewFeatureState>
{
	public LockFeature Feature; //Field offset: 0x48
	public bool NewState; //Field offset: 0x4C

	[JsonConstructor]
	public DataRequestSetNewFeatureState() { }

	public DataRequestSetNewFeatureState(LockFeature feature, bool newState) { }

}

