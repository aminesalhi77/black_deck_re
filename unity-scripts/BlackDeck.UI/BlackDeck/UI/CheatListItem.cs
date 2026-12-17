using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public abstract class CheatListItem : PoolElement
{
	[SerializeField]
	protected TextMeshProUGUI text;

	[SerializeField]
	protected Image checkImage;

	public bool IsSelected { get; protected set; }

	public string TriggerId { get; protected set; }

	public void OnCheckCLicked()
	{
	}

	public override void ResetElement()
	{
	}
}
