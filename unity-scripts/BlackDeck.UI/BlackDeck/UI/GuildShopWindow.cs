using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class GuildShopWindow : BaseWindow, ITopPanelWindow, IGuildWindow
{
	[Space]
	[SerializeField]
	private TopPanel topPanel;

	[SerializeField]
	private DownloadImage backgroundImage;

	[Space]
	[SerializeField]
	private GuildIcon guildIcon;

	[SerializeField]
	[Space]
	private ScrollRect scrollRect;

	[SerializeField]
	private GuildShopDynamicGrid guildShopDynamicGrid;

	[SerializeField]
	[Space]
	private TMP_Text resetTimerText;

	private IFeatureTimer _featureTimer;

	private IFeatureGuilds _featureGuilds;

	private readonly List<GuildShopDynamicController> _dynamicGridControllers;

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

	private void OnGuildChanged(NetworkGuildInfo guildInfo)
	{
	}

	private void OnDataEventGuildShopChanged(IEventBase eventBase)
	{
	}

	private void UpdateShopControllers()
	{
	}

	private void OnTimerUpdated()
	{
	}

	private void UpdateGuildInfo()
	{
	}
}
