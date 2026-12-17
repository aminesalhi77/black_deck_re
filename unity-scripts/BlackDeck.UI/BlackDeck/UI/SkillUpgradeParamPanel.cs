using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class SkillUpgradeParamPanel : PoolElement
{
	[SerializeField]
	private GameObject selfGameObject;

	[SerializeField]
	private CanvasGroup normalState;

	[SerializeField]
	private CanvasGroup upgradeState;

	[Space]
	[SerializeField]
	private TMP_Text skillUpgradeParamText;

	[SerializeField]
	private TMP_Text oldValue;

	[SerializeField]
	private TMP_Text newValue;

	[SerializeField]
	private TMP_Text paramText;

	public void Setup(IConfigAbilityBase ability, string title, string left, string right)
	{
	}
}
