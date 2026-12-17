using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class GuildWarLogPanel : PoolElement
{
	[SerializeField]
	private TMP_Text timeAndPositionText;

	[Space]
	[SerializeField]
	private TMP_Text resultText;

	[SerializeField]
	private TMP_Text resultPointsText;

	[Space]
	[SerializeField]
	private Image resultWinImage;

	[SerializeField]
	private Image resultLoseImage;

	[Space]
	[SerializeField]
	private GameObject captureBlockState;

	[SerializeField]
	private TMP_Text capturePointsText;

	[Space]
	[SerializeField]
	private GuildWarLogInfoBlock leftLogBlock;

	[SerializeField]
	private GuildWarLogInfoBlock rightLogBlock;

	private const string CaptureOffenceFormat = " <sprite name=Skull_gw> <color=#88ff78>+{0}";

	private const string CaptureDefenceFormat = " <sprite name=Skull_gw> <color=#ff878b>+{0}";

	private const string NonePointsFormat = "<sprite name=Skull_gw> +{0}";

	private const string TimeAndPositionFormat = "<color=#c4c4c4>{0} -</color> {1} {2}";

	private const string VictoryLocKey = "PopUps.Guilds.GuildWar.LogPopUp.LogPanel.Victory";

	private const string DefeatLocKey = "PopUps.Guilds.GuildWar.LogPopUp.LogPanel.Defeat";

	private const string LogPanelLocKey = "PopUps.Guilds.GuildWar.LogPopUp.LogPanel.";

	private IFeatureTimer _featureTimer;

	private IFeatureGuilds _featureGuilds;

	private IFeatureGuildWar _featureGuildsWar;

	public override void OnCreate()
	{
	}

	public void Setup(GuildWarLogPopUpDynamicController controller)
	{
	}

	private string GetTimeAgoString(TimeSpan passedTime)
	{
		return null;
	}

	public override void ResetElement()
	{
	}
}
