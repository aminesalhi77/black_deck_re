using System;
using System.Collections.Generic;

namespace BlackDeck;

[Serializable]
public class NetworkParametersProfileSync : NetworkParametersBase
{
	public string BundleName;

	public string BuildVersion;

	public string Place;

	public IReadOnlyDictionary<string, bool> SentData;

	public IReadOnlyDictionary<string, ulong> Revisions;

	public IReadOnlyDictionary<string, string> Data;

	public IReadOnlyDictionary<string, int> PublicStatistics;

	public IReadOnlyDictionary<string, int> LiveOps;

	public IReadOnlyDictionary<string, bool> Compressed;

	public IList<IDataOperation> Operations;

	public bool IsGuildInfo;

	public NetworkParametersProfileSync(string place, string bundleName, IReadOnlyDictionary<string, bool> sentData, IReadOnlyDictionary<string, ulong> revisions, IReadOnlyDictionary<string, string> data, IReadOnlyDictionary<string, bool> compressed, IReadOnlyDictionary<string, int> publicStatistics, IReadOnlyDictionary<string, int> rawLiveOps, bool isGuildInfo, IList<IDataOperation> operations)
	{
	}
}
