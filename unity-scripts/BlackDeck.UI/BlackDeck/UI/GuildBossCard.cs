using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class GuildBossCard : BattleCardUI
{
	[SerializeField]
	private GuildBossFrameCard guildBossFrameCard;

	[SerializeField]
	private GuildBossHpPanel hpPanel;

	[SerializeField]
	private TMP_Text guildBossAbilityStepText;

	[Space]
	[SerializeField]
	private Transform backDarkParticleTransform;

	[SerializeField]
	private ParticlePlay backDarkParticle;

	private IFeatureBattle _featureBattle;

	private IConfigGuildBoss _bossConfig;

	private IConfigGuildBossDifficulty _bossDifficultyConfig;

	public override void OnCreate()
	{
	}

	protected override void SetupImage(string cardID)
	{
	}

	public void SetupGuildBoss(IConfigGuildBoss bossConfig, IConfigGuildBossDifficulty bossDifficultyConfig)
	{
	}

	public void SetAbilityStep(int value)
	{
	}

	public void SetHpProgress(long value, long valueMax)
	{
	}

	public void StartAnimation()
	{
	}

	public void EndAnimation()
	{
	}

	public void PlayFx()
	{
	}

	public void StopFx()
	{
	}
}
