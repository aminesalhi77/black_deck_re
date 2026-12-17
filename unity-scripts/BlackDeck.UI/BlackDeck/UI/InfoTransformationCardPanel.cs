using System;
using UnityEngine;

namespace BlackDeck.UI;

public class InfoTransformationCardPanel : BaseElement
{
	[SerializeField]
	private DownloadImage cardImage;

	private Action _onCardClick;

	public void Setup(string cardId, Action onCardClick)
	{
	}

	public override void ResetElement()
	{
	}

	public void ShowCardInfo()
	{
	}
}
