namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class UserButton : BaseElement
{
	[SerializeField]
	private UserIcon userIcon; //Field offset: 0x30
	private IFeatureGuilds _featureGuilds; //Field offset: 0x38
	private NetworkUserInfo _userInfo; //Field offset: 0x40
	private NetworkGuildInfo _guildInfo; //Field offset: 0x48

	public UserButton() { }

	public virtual void OnCreate() { }

	public void OnUserTap() { }

	public virtual void ResetElement() { }

	public void Setup(NetworkUserInfo userInfo, NetworkGuildInfo guildInfo) { }

}

