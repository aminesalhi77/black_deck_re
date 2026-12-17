using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.UI;

public class GuildWarTopWarriorsPopUp : BaseWindowWithData<GuildWarTopWarriorsPopUpData>, IGuildWindow
{
	[SerializeField]
	[Space]
	private TabsPanel tabsPanel;

	[Space]
	[SerializeField]
	private EffectScroll scrollAttackers;

	[SerializeField]
	private EffectScroll scrollDefenders;

	[Space]
	[SerializeField]
	private GameObject emptyStateAttackers;

	[SerializeField]
	private GameObject emptyStateDefenders;

	private readonly List<GuildWarTopWarriorPlayerInfo> _topAttackers;

	private readonly List<GuildWarTopWarriorPlayerInfo> _topDefenders;

	private IFeatureGuilds _featureGuilds;

	private IFeatureGuildWar _featureGuildWar;

	private IDictionary<string, NetworkGuildWarChampion> _championsAttack;

	private IDictionary<string, NetworkGuildWarChampion> _championsDefend;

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

	private void OnTabSelected(TabInfo tabInfo)
	{
	}

	private void OpenTab(Dictionary<string, (NetworkGuildWarChampion champion, int damage)> users, ICollection<GuildWarTopWarriorPlayerInfo> playerInfos, EffectScroll scroll, GameObject emptyState, bool isAttack)
	{
	}

	private void OnGuildWarsChanged()
	{
	}

	private void ResetScrolls()
	{
	}

	private NetworkGuildWarChampion GetChampionDefend(string userId)
	{
		return null;
	}

	private NetworkGuildWarChampion GetChampionAttack(string userId)
	{
		return null;
	}
}
