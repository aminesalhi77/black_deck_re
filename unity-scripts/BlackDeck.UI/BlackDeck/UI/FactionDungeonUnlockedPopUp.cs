using UnityEngine;

namespace BlackDeck.UI;

public class FactionDungeonUnlockedPopUp : UnlockedPopUp
{
	[SerializeField]
	private StaticButton bgButton;

	[SerializeField]
	private GameObject closeButtonState;

	private IFeatureDungeons _featureDungeons;

	private bool _isUnlockCloseButton;

	public override void OnCreate()
	{
	}

	public override void OnBack()
	{
	}

	protected override void ResetWindow()
	{
	}

	public override void OnPageChanged()
	{
	}

	public void GoToFactionDungeonsTap()
	{
	}
}
