using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class GuildBossHpPanel : BaseElement
{
	[SerializeField]
	private TMP_Text hpText;

	[SerializeField]
	private Slider hpSlider;

	[SerializeField]
	private GameObject infinityState;

	private IFeatureGuilds _featureGuilds;

	private IFeatureGuildBoss _featureGuildBoss;

	private IConfigGuildBoss _bossConfig;

	private IConfigGuildBossDifficulty _bossDifficultyConfig;

	private bool _isOverrideDamage;

	private long _damage;

	private const string InfinityString = "<sprite name=Infinity>";

	public override void OnCreate()
	{
	}

	public void Setup(IConfigGuildBoss bossConfig, IConfigGuildBossDifficulty bossDifficultyConfig, bool isOverrideDamage = false, long damage = 0L)
	{
	}

	public void Setup(long value, long valueMax)
	{
	}

	public override void ResetElement()
	{
	}

	private void SetupInternal(IConfigGuildBoss bossConfig, IConfigGuildBossDifficulty bossDifficultyConfig)
	{
	}

	private void OnGuildBossesChanged()
	{
	}
}
