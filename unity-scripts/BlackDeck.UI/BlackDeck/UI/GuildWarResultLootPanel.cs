using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.UI;

public class GuildWarResultLootPanel : BaseLootPanelWithoutScroll
{
	[Space]
	[SerializeField]
	private Sprite mvpGoldBackSprite;

	[SerializeField]
	private Sprite mvpSilverBackSprite;

	[SerializeField]
	private Sprite mvpBronzeBackSprite;

	private readonly Dictionary<ConfigEnums.GuildWarReward, (IReadOnlyList<IDataModelItem> loot, int pos)> _mvpLoot;

	private readonly string _mvpTextFormat;

	public float RectHeight => 0f;

	public void Setup()
	{
	}

	public override void ResetElement()
	{
	}

	public void AddGuildWarMvpLoot(IReadOnlyList<IDataModelItem> loot, ConfigEnums.GuildWarReward guildWarReward, int position)
	{
	}

	private void CheckMvp(ConfigEnums.GuildWarReward rewardType, int pos, out string mvpText, out Sprite mvpBackSprite)
	{
		mvpText = null;
		mvpBackSprite = null;
	}
}
