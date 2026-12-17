using System;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
internal class LiveOpsBattlePassCommonData
{
	[FromCsv("BackgroundColor")]
	[SerializeField]
	public Color backgroundColor;

	[FromCsv("DefaultOfferId")]
	[SerializeField]
	public string defaultOfferId;

	[SerializeField]
	[FromCsv("PremiumOfferId")]
	public string premiumOfferId;

	[SerializeField]
	[FromCsv("LevelExp")]
	public int levelExp;

	[SerializeField]
	[FromCsv("FirstBonusLevel")]
	public int firstBonusLevel;

	[SerializeField]
	[FromCsv("BonusLevelRepeat")]
	public int bonusLevelRepeat;

	[FromCsv("AdsCooldown")]
	[SerializeField]
	public long adsCooldown;

	[FromCsv("AdsViewExp")]
	[SerializeField]
	public int adsViewExp;

	[FromCsv("LevelUnlockPrice")]
	[SerializeField]
	public int levelUnlockPrice;

	[FromCsv("LevelsUnlockPrice5")]
	[SerializeField]
	public int levelsUnlockPrice5;

	[FromCsv("LevelsUnlockPrice10")]
	[SerializeField]
	public int levelsUnlockPrice10;
}
