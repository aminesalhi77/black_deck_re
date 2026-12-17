using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.UI;

public sealed class LootGroupInfoPopUp : InfoPopUp
{
	[SerializeField]
	private RectTransform chancePanelRect;

	private readonly List<FragmentInfoChanceItem> _chanceItems;

	private const string CHANCE_FORMAT = "{0}%";

	private const string DROP_INTERVAL_FORMAT = "x{0}-{1}";

	private const string DROP_SINGLE_FORMAT = "x{0}";

	private const string SPRITE_FORMAT = "{0}FragmentIcon";

	private readonly Dictionary<string, List<IGameItemWeight>> _dropsDict;

	protected override void ResetWindow()
	{
	}

	public void Setup(IReadOnlyList<IGameItemWeight> items, string infoKey)
	{
	}
}
