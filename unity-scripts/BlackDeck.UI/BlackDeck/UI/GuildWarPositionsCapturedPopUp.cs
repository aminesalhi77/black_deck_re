using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class GuildWarPositionsCapturedPopUp : BaseWindowWithData<GuildWarPositionsCapturedPopUpData>, IGuildWindow
{
	[Header("Controller")]
	[SerializeField]
	private TMP_Text descriptionText;

	[SerializeField]
	private TMP_Text pointsText;

	private IFeatureGuildWar _featureGuildWar;

	private IFeatureGuilds _featureGuilds;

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

	private void OnGuildWarsChanged()
	{
	}
}
