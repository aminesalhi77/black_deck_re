using UnityEngine;

namespace BlackDeck.UI;

public class SummonChip3dWindow : BaseWindow
{
	[SerializeField]
	private Summon3dChipWidget summon3dChipWidget;

	[SerializeField]
	private Vector2 sizeDelta;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public Summon3dChipWidget Summon3dChipWidget => null;

	protected override void OnOpen()
	{
	}

	protected override void ResetWindow()
	{
	}
}
