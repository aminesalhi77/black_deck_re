using UnityEngine;

namespace BlackDeck.UI;

public class GuildCreatedJoinedPopUp : BaseWindowWithData<GuildInfoWindowData>, IGuildWindow
{
	[SerializeField]
	private GuildIconName icon;

	private IFeatureGuilds _featureGuilds;

	private NetworkGuildInfo _guildInfo;

	private bool _isShow;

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

	public override void Hide(bool animated = true)
	{
	}
}
