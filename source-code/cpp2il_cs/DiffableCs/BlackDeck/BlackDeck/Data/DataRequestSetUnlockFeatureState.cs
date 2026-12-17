namespace BlackDeck.Data;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
public sealed class DataRequestSetUnlockFeatureState : BaseRequest<DataRequestSetUnlockFeatureState, DataResultSetUnlockFeatureState>
{
	public UnlockFeature Feature; //Field offset: 0x48
	public bool IsUnlocked; //Field offset: 0x4C

	[JsonConstructor]
	public DataRequestSetUnlockFeatureState() { }

	public DataRequestSetUnlockFeatureState(UnlockFeature feature, bool isUnlocked) { }

}

