using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class GuildWarPointsBar : BaseElement
{
	[SerializeField]
	private GuildIconName leftGuildIcon;

	[SerializeField]
	private GuildIconName rightGuildIcon;

	[Space]
	[SerializeField]
	private TMP_Text leftPointsText;

	[SerializeField]
	private TMP_Text rightPointsText;

	[SerializeField]
	private GuildWarProgressPanel progressPanel;

	private const string PointsLeftFormat = "<sprite name=Skull_gw> {0}";

	private const string PointsRightFormat = "{0} <sprite name=Skull_gw>";

	private IFeatureGuildWar _featureGuildWar;

	private IFeatureGuilds _featureGuilds;

	private string _warId;

	public RectTransform RightGuildIconRect => null;

	public override void OnCreate()
	{
	}

	public void Setup(NetworkGuildWarInfo guildWarInfo)
	{
	}

	public void RefreshBar()
	{
	}

	public void RefreshBar(string warId)
	{
	}

	public override void ResetElement()
	{
	}

	private void SetupBar((int myGuildScore, int enemyGuildScore) points)
	{
	}
}
