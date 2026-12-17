using System;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
public class ConfigAdRewardsBattleRewardLoot : IConfigAdRewardsBattleRewardLoot
{
	[FromCsv("%StageRewardLoot")]
	[SerializeField]
	internal string placeId;

	[SerializeField]
	[FromCsv("Category")]
	internal string category;

	[SerializeField]
	[FromCsv("Tag")]
	internal string tag;

	[SerializeField]
	internal DataLootConfig loot;

	public string PlaceId => null;

	public string Category => null;

	public string Tag => null;

	public IDataLootConfig Loot => null;
}
