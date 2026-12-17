using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class LeaderboardRankPanel : BaseElement
{
	public enum WinPanel
	{
		None = 0,
		Up = 1,
		Down = 2
	}

	[SerializeField]
	private DownloadImage userIcon;

	[SerializeField]
	private Image border;

	[SerializeField]
	private TextMeshProUGUI userName;

	[SerializeField]
	private TextMeshProUGUI cupCount;

	[SerializeField]
	[Space]
	private TextMeshProUGUI winPanelUp;

	[SerializeField]
	private TextMeshProUGUI winPanelDown;

	[SerializeField]
	private GuildIconName guildIconName;

	[SerializeField]
	private EffectGradientText subscriptionNameEffect;

	public override void OnCreate()
	{
	}

	public void SetImage(string userAvatarIcon)
	{
	}

	public void SetText(string userName, string cupCount, bool isSubscription)
	{
	}

	public void SetWinPanel(WinPanel winPanel, string text)
	{
	}

	public void ShowBorder()
	{
	}

	public void HideBorder()
	{
	}

	public void SetGuildInfo(NetworkGuildInfo guildInfo)
	{
	}

	public void SetUserInfo(NetworkUserInfo userInfo)
	{
	}

	public override void ResetElement()
	{
	}

	private void SetUserName(string userNameString)
	{
	}

	private void SetUserAvatar(string avatarIcon)
	{
	}
}
