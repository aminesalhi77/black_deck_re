using System;
using System.Collections.Generic;

namespace BlackDeck;

[Serializable]
public class NetworkParametersProfileCheck : NetworkParametersBase
{
	public IReadOnlyDictionary<string, ulong> Revisions;

	public string BundleName;

	public new int AbGroup;

	public NetworkParametersProfileCheck(IReadOnlyDictionary<string, ulong> revisions, string bundleName, int abGroup)
	{
	}
}
