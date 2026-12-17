using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class BattleCardEffectButtonPanel : BaseElement
{
	[SerializeField]
	private TMP_Text buttonLabel;

	[SerializeField]
	private TMP_Text buttonAdditionalLabel;

	[SerializeField]
	private GameObject buttonBackIcon;

	[SerializeField]
	private GameObject buttonEffectsBar;

	[SerializeField]
	private BattleCardEffectIcon[] buttonIconBar;

	public void SetState(bool isEffectInfo)
	{
	}

	public void Setup(IEnumerable<IBattleCardEffectUIData> data)
	{
	}

	public override void ResetElement()
	{
	}
}
