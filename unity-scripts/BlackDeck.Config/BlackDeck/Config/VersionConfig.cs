using System;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
public class VersionConfig : IVersionConfig
{
	[SerializeField]
	private string _appVersion;

	[SerializeField]
	private string _configVersion;

	public string AppVersion => null;

	public string ConfigVersion => null;

	public VersionConfig(string appVersion, string configVersion)
	{
	}

	public VersionConfig(Version appVersion, string configVersion)
	{
	}
}
