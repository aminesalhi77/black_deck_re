using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class BattleCardEffectIcon : BaseElement
{
	[SerializeField]
	private DownloadImage effectImage;

	[SerializeField]
	private Image background;

	[SerializeField]
	private GameObject durationPanel;

	[SerializeField]
	private TMP_Text durationLabel;

	[SerializeField]
	private bool isShowDurationPanel;

	public void Setup(IBattleCardEffectUIData data)
	{
	}

	public override void ResetElement()
	{
	}
}
