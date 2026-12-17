using System;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
public class ConfigAdRewardsPlace : IConfigAdRewardsPlace
{
	[SerializeField]
	[FromCsv("%PlaceId")]
	internal string placeId;

	[SerializeField]
	[FromCsv("Active")]
	internal bool isActive;

	[FromCsv("VideoCount")]
	[SerializeField]
	internal int videoCount;

	[SerializeField]
	[FromCsv("RewardParam")]
	internal int rewardParam;

	[SerializeField]
	[FromCsv("ExtraParam")]
	internal int extraParam;

	public string PlaceId => null;

	public bool IsActive => false;

	public int VideoCount => 0;

	public int RewardParam => 0;

	public int ExtraParam => 0;
}
