using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "ConfigGuildDonationLimits", menuName = "ScriptableObject/Guilds/GuildDonationLimits", order = 103)]
public class ConfigGuildDonationLimits : BaseConfig, IConfigGuildDonationLimits, IAutoConfigurable
{
	[SerializeField]
	internal List<ConfigGuildDonation> configGuildDonations;

	private Dictionary<ConfigEnums.RarityType, List<ConfigGuildDonation>> _donationsLimitsDict;

	public int GetDonationHelpLimit(ConfigEnums.RarityType rarityType, int campaingChapter)
	{
		return 0;
	}

	public int GetDonationRequestLimit(ConfigEnums.RarityType rarityType, int campaingChapter)
	{
		return 0;
	}

	public IReadOnlyList<IDataLootConfig> GetDonationLoot(ConfigEnums.RarityType rarityType, int campaingChapter)
	{
		return null;
	}

	private void Prepare()
	{
	}

	public void UpdateConfig(bool strict)
	{
	}
}
