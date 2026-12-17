using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class GuildFeaturesInfoPopUp : BaseWindow, IGuildWindow
{
	[Space]
	[SerializeField]
	private EffectScroll scroll;

	[Space]
	[SerializeField]
	private TMP_Text titleText;

	[SerializeField]
	private TMP_Text commingSoonText;

	[SerializeField]
	[Space]
	private GuildFeaturesInfoBlock[] infoBlocks;

	[Space]
	[SerializeField]
	private GuildBossPanel guildBossPanel;

	private IFeatureGuilds _featureGuilds;

	private IFeatureGuildBoss _featureGuildBoss;

	private readonly string localizeFormat;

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

	private void SetupText(string localizeKey, TMP_Text text)
	{
	}

	private void OnJoinLeaveGuild()
	{
	}
}
