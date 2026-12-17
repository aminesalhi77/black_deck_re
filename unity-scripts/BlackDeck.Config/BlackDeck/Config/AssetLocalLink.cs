using System;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
public class AssetLocalLink
{
	[SerializeField]
	[FromCsv("Remote")]
	private string remoteAsset;

	[FromCsv("Local")]
	[SerializeField]
	private string localAsset;

	public string RemoteAsset => null;

	public string LocalAsset => null;
}
