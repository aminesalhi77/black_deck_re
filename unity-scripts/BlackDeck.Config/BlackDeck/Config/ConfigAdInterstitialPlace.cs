using System;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
public class ConfigAdInterstitialPlace : IConfigAdInterstitialPlace
{
	[FromCsv("%PlaceId")]
	[SerializeField]
	internal string placeId;

	[FromCsv("Active")]
	[SerializeField]
	internal bool isActive;

	public string PlaceId => null;

	public bool IsActive => false;
}
