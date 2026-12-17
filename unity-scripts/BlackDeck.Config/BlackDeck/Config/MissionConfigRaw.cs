using UnityEngine;

namespace BlackDeck.Config;

internal class MissionConfigRaw : MissionConfig, ISerializationCallbackReceiver
{
	[SerializeField]
	private string type;

	[SerializeField]
	private string triggerType;

	[SerializeField]
	private string[] triggerConditions;

	void ISerializationCallbackReceiver.OnBeforeSerialize()
	{
	}

	void ISerializationCallbackReceiver.OnAfterDeserialize()
	{
	}
}
