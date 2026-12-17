using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.UI;

public class GuildBossTopDamagePopUp : BaseWindowWithData<GuildBossTopDamageWindowData>, IGuildWindow
{
	[SerializeField]
	private EffectScroll scroll;

	[SerializeField]
	private GameObject emptyState;

	[SerializeField]
	private Transform rootPanels;

	private IFeatureGuilds _featureGuilds;

	private readonly List<DamagePlayerInfo> _userPanels;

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

	private void UpdateInfo()
	{
	}

	private void OnGuildChanged(NetworkGuildInfo guildInfo)
	{
	}
}
