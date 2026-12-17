using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

public class ModuleRemoteConfigOverwrite : MonoBehaviour, IRemoteConfigOverwrite, IModule
{
	[SerializeField]
	private RemoteConfigOverwrite remoteConfigOverwrite;

	public int Order => 0;

	public string OverwriteIdPrefsKey => null;

	public IEnumerable<string> ConfigsName => null;

	public string? GetOverwriteId(int index)
	{
		return null;
	}

	public void Apply(SayKitRemoteConfig remoteConfig)
	{
	}
}
