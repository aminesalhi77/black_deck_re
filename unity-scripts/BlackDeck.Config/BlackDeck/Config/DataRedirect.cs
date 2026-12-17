using System;
using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
internal class DataRedirect : IDataRedirect
{
	[SerializeField]
	private ConfigEnums.RedirectZone redirectZone;

	[SerializeField]
	private List<ConfigEnums.RedirectType> redirectTypes;

	public ConfigEnums.RedirectZone RedirectZone => ConfigEnums.RedirectZone.None;

	public IReadOnlyList<ConfigEnums.RedirectType> RedirectTypes => null;

	public DataRedirect(ConfigEnums.RedirectZone redirectZone, List<ConfigEnums.RedirectType> redirectTypes)
	{
	}
}
