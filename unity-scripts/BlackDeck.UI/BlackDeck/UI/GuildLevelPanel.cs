using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class GuildLevelPanel : PoolElement
{
	[SerializeField]
	private Slider progressBarSlider;

	[SerializeField]
	private TMP_Text guildLevelText;

	[SerializeField]
	[Space]
	private GameObject progressBarState;

	[SerializeField]
	private RectTransform lootTransform;

	[SerializeField]
	private Image dotLineImage;

	[SerializeField]
	private RectTransform pointerRect;

	[SerializeField]
	private GameObject previousRewardsState;

	private readonly List<GuildLevelLootItem> _guildLevelItems;

	private readonly List<GuildLevelFeatureItem> _guildLevelFeatureItems;

	public RectTransform PointerRect => null;

	public void Setup(IReadOnlyList<IDataModelItem> rewards, int configLevel, int guildLevel, int guildExp, int shopSlotsCount)
	{
	}

	public override void ResetElement()
	{
	}
}
