using System;
using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.UI;

public class GuildBossMapWindow : BaseWindow, ITopPanelWindow, IGuildWindow
{
	[Serializable]
	public class GuildBossTypeAndPanel
	{
		public ConfigEnums.GuildBossType id;

		public GuildBossMapPanel panel;
	}

	[SerializeField]
	private TopPanel topPanel;

	[SerializeField]
	private GuildIcon guildIcon;

	[SerializeField]
	private DownloadImage backgroundTopImage;

	[SerializeField]
	private DownloadImage backgroundBotomImage;

	[Space]
	[SerializeField]
	private List<GuildBossTypeAndPanel> bosses;

	private IFeatureGuilds _featureGuilds;

	private IFeatureGuildBoss _featureGuildBoss;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public ITopPanel TopPanel => null;

	public override void OnCreate()
	{
	}

	protected override void OnOpen()
	{
	}

	protected override void ResetWindow()
	{
	}

	public void OnGuildTap()
	{
	}

	public void OpenGuildChatOnClick()
	{
	}

	public void OnInfoTap()
	{
	}
}
