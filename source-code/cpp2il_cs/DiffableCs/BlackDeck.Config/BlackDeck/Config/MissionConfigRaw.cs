namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
internal class MissionConfigRaw : MissionConfig, ISerializationCallbackReceiver
{
	[SerializeField]
	private string type; //Field offset: 0x88
	[SerializeField]
	private string triggerType; //Field offset: 0x90
	[SerializeField]
	private String[] triggerConditions; //Field offset: 0x98

	public MissionConfigRaw() { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

}

