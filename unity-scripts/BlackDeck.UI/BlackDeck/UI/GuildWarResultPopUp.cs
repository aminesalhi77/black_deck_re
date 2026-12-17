using UnityEngine;

namespace BlackDeck.UI;

public class GuildWarResultPopUp : BaseWindowWithData<GuildWarResultWindowData>, IGuildWindow
{
	[Space]
	[SerializeField]
	private GuildWarResultPanel guildWarResultPanel;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	protected override void OnOpen()
	{
	}

	protected override void ResetWindow()
	{
	}

	public void OnClaimTap()
	{
	}
}
