using UnityEngine;

namespace BlackDeck.UI;

public class GuildBossRulesPopUp : RulesPopUp
{
	[SerializeField]
	private GuildBossPanel guildBossPanel;

	private IFeatureGuildBoss _featureGuildBoss;

	public override void OnCreate()
	{
	}

	protected override void OnOpen()
	{
	}
}
