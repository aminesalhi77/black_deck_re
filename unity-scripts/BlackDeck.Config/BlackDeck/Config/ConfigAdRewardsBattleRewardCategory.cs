using System;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
public class ConfigAdRewardsBattleRewardCategory : IConfigAdRewardsBattleRewardCategory
{
	[SerializeField]
	[FromCsv("%StageRewardCategories")]
	internal string category;

	[SerializeField]
	[FromCsv("MaxDailyRewards")]
	internal int maxDailyRewards;

	[SerializeField]
	[FromCsv("MaxConsecutiveRewards")]
	internal int maxConsecutiveRewards;

	[SerializeField]
	[FromCsv("Cooldown")]
	internal int cooldown;

	[SerializeField]
	[FromCsv("SkipCooldown")]
	internal int skipCooldown;

	public string Category => null;

	public int MaxDailyRewards => 0;

	public int MaxConsecutiveRewards => 0;

	public int Cooldown => 0;

	public int SkipCooldown => 0;
}
