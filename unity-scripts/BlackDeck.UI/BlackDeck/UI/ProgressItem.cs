using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class ProgressItem : GameItem
{
	[SerializeField]
	private TMP_Text rankText;

	[SerializeField]
	private GameObject checkState;

	private readonly DisabledState _disabledState;

	public void Setup(IDataModelItem item, int rank)
	{
	}

	public override void ResetElement()
	{
	}

	public void SetDisableState(bool isReceivedState)
	{
	}
}
