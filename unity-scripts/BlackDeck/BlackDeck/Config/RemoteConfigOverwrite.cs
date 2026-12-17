using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "RemoteConfigOverwrite", menuName = "ScriptableObject/RemoteConfigOverwrite/RemoteConfigOverwrite")]
public class RemoteConfigOverwrite : ScriptableObject
{
	private const string OVERWRITE_ID_PREFS_KEY = "RemoteConfigOverwriteId";

	[SerializeField]
	private TextAsset[] localRemoteConfigOverrides;

	public string OverwriteIdPrefsKey => null;

	public IEnumerable<string> ConfigsName => null;

	public string? GetOverwriteId(int index)
	{
		return null;
	}

	public void Apply(SayKitRemoteConfig remoteConfig)
	{
	}

	private bool TryGetOverwrite(int index, out TextAsset overwrite)
	{
		overwrite = null;
		return false;
	}
}
