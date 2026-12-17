using System;

namespace BlackDeck.UI;

public class ConfirmGuildNameWindowData : WindowData
{
	public string Name;

	public NetworkGuildInfo GuildInfo;

	public Action<string> OnNameChanged;
}
