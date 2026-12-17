using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class LiveOpsPlayerInfo : PoolElement
{
	[Space]
	[SerializeField]
	private TMP_Text rankText;

	[SerializeField]
	private TMP_Text nameText;

	[SerializeField]
	private TMP_Text pointsText;

	[SerializeField]
	[Space]
	private GameObject bgLightState;

	[SerializeField]
	private PositionIcon positionIcon;

	[SerializeField]
	private DownloadImage iconImage;

	[SerializeField]
	[Space]
	private RectTransform lootPanel;

	[Space]
	[SerializeField]
	private EffectGradientText goldenNameEffect;

	private readonly List<LiveOpsLeaderboardLootItem> _selectLoots;

	public void SetupLoot(List<IDataModelItem> loots)
	{
	}

	public void SetupEntity(ILiveOpsEntity liveOpsEntity, int position, string pointsText)
	{
	}

	public void SetupLeaderboard(IConfigLiveOpsLeaderboard leaderboard)
	{
	}

	public void SetupPosition(int position)
	{
	}

	public void EnableLightImage()
	{
	}

	public override void ResetElement()
	{
	}
}
