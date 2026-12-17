using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class ArenaLeagueInfo : BaseElement
{
	[SerializeField]
	private TMP_Text deckStrengthBonus;

	[SerializeField]
	private TMP_Text medalBonus;

	[SerializeField]
	private DownloadImage medalBonusIcon;

	[Space]
	[SerializeField]
	private RectTransform deckStrengthBonusPos;

	[SerializeField]
	private RectTransform medalBonusPos;

	[SerializeField]
	[Space]
	private Transform rewardsRoot;

	[Space]
	[SerializeField]
	private ArenaLeagueRewardElement leagueReward;

	private IFeatureArena _featureArena;

	private ConfigEnums.ResourceType _medalResType;

	private readonly List<GameItem> _gameItems;

	public override void OnCreate()
	{
	}

	internal void Setup(IConfigArenaLeague leagueCfg)
	{
	}

	public override void ResetElement()
	{
	}

	public void OnStrengthBonusInfoClick()
	{
	}

	public void OnMedalBonusInfoClick()
	{
	}

	private void SetupMedalBonus(IConfigArenaLeague leagueCfg)
	{
	}

	private void SetupRewards(IConfigArenaLeague leagueCfg)
	{
	}
}
