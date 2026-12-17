using UnityEngine;

namespace BlackDeck.UI;

public class GuildWarInfoRulesPanel : BaseElement
{
	[SerializeField]
	private EffectScroll scroll;

	[SerializeField]
	private RuleBlock[] blocks;

	[Space]
	[SerializeField]
	private string localizeKey;

	public void Setup()
	{
	}
}
