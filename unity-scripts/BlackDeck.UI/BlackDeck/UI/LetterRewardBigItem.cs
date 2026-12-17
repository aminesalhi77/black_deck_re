using UnityEngine;

namespace BlackDeck.UI;

public class LetterRewardBigItem : GameItem
{
	[SerializeField]
	private GameObject checkState;

	private readonly DisabledState _disabledState;

	public void SetDisabledState(bool isDisabledState)
	{
	}

	public override void ResetElement()
	{
	}
}
