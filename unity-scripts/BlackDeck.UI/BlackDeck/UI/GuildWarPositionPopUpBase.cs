using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.UI;

public abstract class GuildWarPositionPopUpBase<T> : BaseWindowWithData<T>, IGuildWindow where T : GuildWarPositionPopUpDataBase
{
	[SerializeField]
	private List<GuildWarBastionInfo> bastionInfos;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	protected override void OnOpen()
	{
	}

	public void OnActionTap()
	{
	}

	private void SetupPosition(int index, ConfigEnums.GuildWarPosition position)
	{
	}
}
