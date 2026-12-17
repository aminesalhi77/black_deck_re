using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using UnityEngine;

namespace BlackDeck;

[Serializable]
public class BundlesConfig
{
	[JsonIgnore]
	public Version? version;

	[SerializeField]
	[JsonProperty("bundles")]
	private List<Bundle> bundles;

	[JsonProperty("version")]
	private string SerializeVersionField
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public Bundle GetBundle(int abGroup)
	{
		return null;
	}
}
