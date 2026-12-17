using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.UI;

public class GuildPastWarsResultPopUp : BaseWindowWithData<GuildWarResultWindowData>, IGuildWindow
{
	[SerializeField]
	[Space]
	private EffectScroll scroll;

	[SerializeField]
	private RectTransform resultPanelsParent;

	private List<GuildWarResultPanel> _guildWarResultPanels;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	protected override void OnOpen()
	{
	}

	protected override void ResetWindow()
	{
	}

	public void OnClaimAllTap()
	{
	}
}
