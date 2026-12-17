using UnityEngine;

namespace BlackDeck.UI;

public class RulesPopUp : BaseWindow
{
	[SerializeField]
	private EffectScroll scroll;

	[SerializeField]
	private RuleBlock[] blocks;

	[SerializeField]
	private string localizeKey;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	protected override void OnOpen()
	{
	}
}
