using UnityEngine;

namespace BlackDeck.UI;

public class GuildBossMapPanel : BaseElement
{
	[SerializeField]
	private GuildBossPanel normalPanel;

	[SerializeField]
	private GuildBossPanel disabledPanel;

	[SerializeField]
	private GameObject normalState;

	[SerializeField]
	private GameObject disabledState;

	[SerializeField]
	private GameObject alertState;

	private IFeatureGuildBoss _featureGuildBoss;

	private IConfigGuildBoss _bossConfig;

	public override void OnCreate()
	{
	}

	public void Setup(IConfigGuildBoss bossConfig)
	{
	}

	public override void ResetElement()
	{
	}

	public void OnTap()
	{
	}

	private void UpdateInfo()
	{
	}

	private void OnGuildBossesStateChanged()
	{
	}

	private void OnGuildBossChestClaimed(ConfigEnums.GuildBossType bossType, ConfigEnums.GuildBossDifficulty _)
	{
	}
}
