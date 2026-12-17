using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class InfoPanel : BaseMessagePanel
{
	[SerializeField]
	private TMP_Text messageText;

	[SerializeField]
	private VerticalLayoutGroup verticalLayoutGroup;

	public override void Setup(IBaseChatMessage chatMessage)
	{
	}

	public override float GetHeight(IBaseChatMessage chatMessage)
	{
		return 0f;
	}

	private string GetMessage(IBaseChatMessage chatMessage)
	{
		return null;
	}
}
