using System;
using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
public class ConfigGuildDonation : IConfigGuildDonation
{
	[SerializeField]
	internal int limitChapter;

	[SerializeField]
	internal int requestLimit;

	[SerializeField]
	internal int donationLimit;

	[SerializeField]
	internal List<DataLootConfig> donationReward;

	[SerializeField]
	internal ConfigEnums.RarityType rarityType;

	public ConfigEnums.RarityType RarityType => ConfigEnums.RarityType.None;

	public int LimitChapter => 0;

	public int RequestLimit => 0;

	public int DonationLimit => 0;

	public IReadOnlyList<IDataLootConfig> Loot => null;

	public ConfigGuildDonation(int limitChapter, int requestLimit, int donationLimit, ConfigEnums.RarityType rarity, List<DataLootConfig> loot)
	{
	}
}
