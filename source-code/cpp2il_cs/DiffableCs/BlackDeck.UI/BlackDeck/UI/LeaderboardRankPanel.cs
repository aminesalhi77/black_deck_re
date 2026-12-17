namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class LeaderboardRankPanel : BaseElement
{
	[NullableContext(0)]
	internal enum WinPanel
	{
		None = 0,
		Up = 1,
		Down = 2,
	}

	[SerializeField]
	private DownloadImage userIcon; //Field offset: 0x30
	[SerializeField]
	private Image border; //Field offset: 0x38
	[SerializeField]
	private TextMeshProUGUI userName; //Field offset: 0x40
	[SerializeField]
	private TextMeshProUGUI cupCount; //Field offset: 0x48
	[SerializeField]
	[Space]
	private TextMeshProUGUI winPanelUp; //Field offset: 0x50
	[SerializeField]
	private TextMeshProUGUI winPanelDown; //Field offset: 0x58
	[SerializeField]
	private GuildIconName guildIconName; //Field offset: 0x60
	[SerializeField]
	private EffectGradientText subscriptionNameEffect; //Field offset: 0x68

	public LeaderboardRankPanel() { }

	public void HideBorder() { }

	public virtual void OnCreate() { }

	public virtual void ResetElement() { }

	public void SetGuildInfo(NetworkGuildInfo guildInfo) { }

	public void SetImage(string userAvatarIcon) { }

	public void SetText(string userName, string cupCount, bool isSubscription) { }

	private void SetUserAvatar(string avatarIcon) { }

	public void SetUserInfo(NetworkUserInfo userInfo) { }

	private void SetUserName(string userNameString) { }

	public void SetWinPanel(WinPanel winPanel, string text) { }

	public void ShowBorder() { }

}

