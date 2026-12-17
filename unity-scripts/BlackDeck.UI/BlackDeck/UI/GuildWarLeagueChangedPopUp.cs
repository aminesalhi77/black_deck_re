using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class GuildWarLeagueChangedPopUp : BaseWindowWithData<GuildWarLeagueChangedWindowData>, IGuildWindow
{
	[SerializeField]
	[Space]
	private TMP_Text titleText;

	[SerializeField]
	[Space]
	private DownloadImage leagueImage;

	[SerializeField]
	private TMP_Text leagueName;

	[Space]
	[SerializeField]
	private ParticlePlay particlePlay;

	[SerializeField]
	private ParticleSystem[] particles;

	[Space]
	[SerializeField]
	private Color _bronzeColor;

	[SerializeField]
	private Color _silverColor;

	[SerializeField]
	private Color _goldColor;

	[SerializeField]
	private Color _crystalColor;

	private IFeatureGuildWar _featureGuildWar;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public override void OnCreate()
	{
	}

	protected override void OnOpen()
	{
	}

	private void SetupParticles()
	{
	}

	protected override void ResetWindow()
	{
	}
}
