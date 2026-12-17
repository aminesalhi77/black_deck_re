using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class GodsCardsCheatWindow : BaseWindow
{
	[SerializeField]
	protected ScrollRect scroll;

	[SerializeField]
	protected GodsCheatCardsDynamicGrid godsCheatCardsDynamicGrid;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public void Setup()
	{
	}

	protected override void ResetWindow()
	{
	}

	public void OnApplyTap()
	{
	}

	public override void Hide(bool animated = true)
	{
	}

	private void OnCardTap(CardUI card)
	{
	}
}
