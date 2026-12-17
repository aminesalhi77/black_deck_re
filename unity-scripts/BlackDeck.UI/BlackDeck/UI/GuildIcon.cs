using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class GuildIcon : BaseElement
{
	[SerializeField]
	private DownloadImage iconBack;

	[SerializeField]
	private DownloadImage iconFront;

	[SerializeField]
	private GameObject iconFrontState;

	[SerializeField]
	[Space]
	private TMP_Text levelText;

	[SerializeField]
	private GameObject levelState;

	[SerializeField]
	[Space]
	private DownloadImage leagueIcon;

	[SerializeField]
	private GameObject leagueState;

	private const string NameIconPrefixBack = "Guild_banner_back_";

	private const string NameIconPrefixFront = "Guild_banner_front_";

	private const string NameIconNoGuildBack = "Guild_banner_back_no_guild";

	public virtual void Setup(NetworkGuildInfo? guildInfo, bool isHideLevel = false, bool isHideLeague = true)
	{
	}

	public void Setup(int back, int front)
	{
	}

	public override void ResetElement()
	{
	}
}
