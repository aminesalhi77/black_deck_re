using UnityEngine;

namespace BlackDeck.UI;

public class StageInfoCardUI : CardBaseUI
{
	[SerializeField]
	[Space]
	private AttackTypeIcon attackTypeIcon;

	[SerializeField]
	private RectTransform attackTypeIconRect;

	[SerializeField]
	private PanelCardRarity cardRarity;

	[Space]
	[SerializeField]
	private GameObject infoPanel;

	[SerializeField]
	private GameObject bossLabel;

	[SerializeField]
	private GameObject dungeonBossLabel;

	[SerializeField]
	private GameObject heroFrameState;

	[Space]
	[SerializeField]
	private DefaultButton button;

	public IDeckCard Card { get; set; }

	public void Setup(IDeckCard card, bool showIconClass, bool bigIconClass, Vector2? cardSize = null)
	{
	}

	public void OnButtonClick()
	{
	}

	public override void ResetElement()
	{
	}

	protected override bool RarityFrameVisible()
	{
		return false;
	}
}
