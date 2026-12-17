using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class GuildBossCantEnterPopUp : BaseWindowWithData<GuildBossCantEnterWindowData>, IGuildWindow
{
	[Space]
	[SerializeField]
	private TopPanel topPanel;

	[Space]
	[SerializeField]
	private TMP_Text titleText;

	[SerializeField]
	private TMP_Text descriptionText;

	[Space]
	[SerializeField]
	private GameObject guildBossImageState;

	[SerializeField]
	private GameObject alreadyAttackedImageState;

	[SerializeField]
	private GameObject particleState;

	[Space]
	[SerializeField]
	private TimerBarUI timerBar;

	private IConfigGuildBoss _bossConfig;

	private IFeatureGuilds _featureGuilds;

	private IFeatureGuildBoss _featureGuildBoss;

	private IFeatureTimer _featureTimer;

	private const string _localizeCantEnterKey = "PopUps.Guilds.GuildBoss.CantEnterPopUp.";

	private const string _localizePickAnotherCardsKey = "PopUps.Guilds.GuildBoss.PickAnotherCardsPopUp.";

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public override void OnCreate()
	{
	}

	protected override void OnOpen()
	{
	}

	protected override void ResetWindow()
	{
	}

	public override void OnBack()
	{
	}

	private void OnTimerUpdated()
	{
	}

	private void OnGuildBossesChanged()
	{
	}

	private void OnGuildBossesStateChanged()
	{
	}

	private void CheckBoss()
	{
	}
}
