using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class GuildWarInfoTrophiesPanel : BaseElement
{
	[SerializeField]
	private DownloadImage bronzeIcon;

	[SerializeField]
	private DownloadImage silverIcon;

	[SerializeField]
	private DownloadImage goldIcon;

	[SerializeField]
	private DownloadImage crystalIcon;

	[SerializeField]
	private TMP_Text desctiptionText;

	[Space]
	[SerializeField]
	private TabsPanel tabsPanel;

	[Space]
	[SerializeField]
	private TMP_Text dailyChampionWinAmountText;

	[SerializeField]
	private TMP_Text dailyRegularWinAmountText;

	[SerializeField]
	private TMP_Text dailyChampionDrawAmountText;

	[SerializeField]
	private TMP_Text dailyRegularDrawAmountText;

	[SerializeField]
	private TMP_Text dailyChampionLoseAmountText;

	[SerializeField]
	private TMP_Text dailyRegularLoseAmountText;

	[Space]
	[SerializeField]
	private RectTransform weeklyRuleItemsContent;

	[Space]
	[SerializeField]
	private TMP_Text[] mvpAttackAmountTexts;

	[SerializeField]
	private TMP_Text[] mvpDefendsAmountTexts;

	private readonly List<GuildWarTrophiesWeeklyRuleItem> _weeklyRuleItems;

	private const string AmountFormat = "<sprite name=GuildCoin> x{0}";

	private const string TrophiesTabLocKey = "PopUps.Guilds.GuildWar.InfoPopUp.TrophiesTab.";

	public override void OnCreate()
	{
	}

	public void Setup(ConfigEnums.GuildWarLeague league)
	{
	}

	public override void ResetElement()
	{
	}

	private void OnTabSelected(TabInfo tabInfo)
	{
	}

	private void SetupDailyPanel(ConfigEnums.GuildWarLeague league)
	{
	}

	private void SetDailyRewardText(ConfigEnums.GuildWarLeague league, ConfigEnums.GuildWarReward rewardType, TMP_Text dailyRewardText)
	{
	}

	private void SetupWeeklyPanel(ConfigEnums.GuildWarLeague league)
	{
	}

	private int GetGuildCoinsAmount(IReadOnlyList<IDataLootConfig> loot)
	{
		return 0;
	}

	private void SetupMvpPanel(ConfigEnums.GuildWarLeague league)
	{
	}

	private void SetMvpReward(IReadOnlyList<IConfigGuildWarReward> mvpRewards, TMP_Text[] mvpAmountTexts)
	{
	}
}
