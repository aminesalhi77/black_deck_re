using System;
using System.Collections.Generic;

namespace BlackDeck;

[Serializable]
public class NetworkParametersProfileGet : NetworkParametersBase
{
	public string BuildVersion;

	public string BuildHash;

	public string Place;

	public IReadOnlyDictionary<string, bool>? SentData;

	public IReadOnlyDictionary<string, string>? LocalData;

	public bool IsCompressed;

	public NetworkParametersProfileGet(string place, IReadOnlyDictionary<string, bool>? sentData, IReadOnlyDictionary<string, string>? localData, bool isCompressed)
	{
	}
}
