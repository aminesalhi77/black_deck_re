using System;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
public class ConfigTraitLevel : IConfigTraitLevel
{
	[SerializeField]
	[FromCsv("Level")]
	private int level;

	[SerializeField]
	[FromCsv("Coin price")]
	private int coinPrice;

	[SerializeField]
	[FromCsv("StarDust price")]
	private int starDustPrice;

	[SerializeField]
	[FromCsv("Number of cards")]
	private int cardsCount;

	[SerializeField]
	[FromCsv("Stars of cards")]
	private int cardRank;

	[SerializeField]
	[FromCsv("Class Points")]
	private int classPoints;

	[SerializeField]
	[FromCsv("Level Points")]
	private int levelPoints;

	[SerializeField]
	[FromCsv("Traits strength bonus")]
	private int strengthBonus;

	[SerializeField]
	[FromCsv("Anti Critical Chance")]
	private int antiCriticalChance;

	[FromCsv("Anti Critical Damage")]
	[SerializeField]
	private int antiCriticalDamage;

	public int StrengthBonus => 0;

	public int LevelPoints => 0;

	public int ClassPoints => 0;

	public int CardRank => 0;

	public int CardsCount => 0;

	public int CoinPrice => 0;

	public int StarDustPrice => 0;

	public int Level => 0;

	public int AntiCritChance => 0;

	public int AntiCritDamage => 0;

	public bool IsValid()
	{
		return false;
	}
}
