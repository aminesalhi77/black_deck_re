using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public sealed class ResourcePanel : BaseElement
{
	[SerializeField]
	private DownloadImage image;

	[SerializeField]
	private TMP_Text resourceText;

	public void Setup(ConfigEnums.ResourceType resourceType, string text)
	{
	}

	public override void ResetElement()
	{
	}
}
