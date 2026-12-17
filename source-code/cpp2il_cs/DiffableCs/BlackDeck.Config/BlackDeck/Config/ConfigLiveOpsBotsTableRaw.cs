namespace BlackDeck.Config;

internal class ConfigLiveOpsBotsTableRaw : ConfigLiveOpsBotsTable, ISerializationCallbackReceiver
{
	[Nullable(1)]
	[SerializeField]
	private LiveOpsBotsTableCommonData rawData; //Field offset: 0x48

	public ConfigLiveOpsBotsTableRaw() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

}

