using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class CardHpBar : BaseElement
{
	[SerializeField]
	private TextMeshProUGUI hpText;

	private BigNumber _lastValueHp;

	public TextMeshProUGUI HpText => null;

	public void UpdateHpValue(BigNumber value)
	{
	}

	public new void ResetElement()
	{
	}
}
