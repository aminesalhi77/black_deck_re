using UnityEngine;

namespace BlackDeck.Config;

internal class ConfigLiveOpsBotsTableRaw : ConfigLiveOpsBotsTable, ISerializationCallbackReceiver
{
	[SerializeField]
	private LiveOpsBotsTableCommonData rawData;

	public void OnBeforeSerialize()
	{
	}

	public void OnAfterDeserialize()
	{
	}
}
