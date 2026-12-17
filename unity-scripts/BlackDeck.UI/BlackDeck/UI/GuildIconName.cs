using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class GuildIconName : GuildIcon
{
	[SerializeField]
	private TMP_Text nameText;

	[SerializeField]
	private int nameTextMaxSymbols;

	private const string NoGuildLocalizeKey = "PopUps.Rank.NoClan";

	private const string DeletedGuildLocalizeKey = "Info.Guilds.GuildWar.DeletedGuild";

	public override void Setup(NetworkGuildInfo guildInfo, bool isHideLevel = false, bool isHideLeague = true)
	{
	}

	public void SetupDeletedGuild(NetworkGuildInfo guildInfo, bool isHideLevel = false, bool isShowDeleted = false)
	{
	}
}
