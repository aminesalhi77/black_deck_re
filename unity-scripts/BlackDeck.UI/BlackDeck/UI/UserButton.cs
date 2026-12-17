using UnityEngine;

namespace BlackDeck.UI;

public class UserButton : BaseElement
{
	[SerializeField]
	private UserIcon userIcon;

	private IFeatureGuilds _featureGuilds;

	private NetworkUserInfo _userInfo;

	private NetworkGuildInfo _guildInfo;

	public override void OnCreate()
	{
	}

	public void Setup(NetworkUserInfo userInfo, NetworkGuildInfo guildInfo)
	{
	}

	public override void ResetElement()
	{
	}

	public void OnUserTap()
	{
	}
}
