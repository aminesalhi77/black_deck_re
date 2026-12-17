using System;
using Newtonsoft.Json;
using UnityEngine;

namespace BlackDeck;

[Serializable]
public class Bundle
{
	[JsonProperty("name")]
	public string name;

	[JsonProperty("size")]
	public int size;

	[JsonProperty("hash")]
	public string hash;

	[JsonProperty("abGroup")]
	public int abGroup;

	public string DistributorName => null;

	public string Key => null;

	public override string ToString()
	{
		return null;
	}

	public Hash128 GetHash()
	{
		return default;
	}
}
