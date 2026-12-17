using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class PositionIcon : BaseElement
{
	[SerializeField]
	private DownloadImage backIcon;

	[SerializeField]
	private TMP_Text positionText;

	private const string BackNamePrefix = "arena_position_back_";

	private readonly Dictionary<int, string> BackNames;

	public void Setup(int position, bool isSetPositionText = true)
	{
	}

	public void SetPositionText(string position)
	{
	}

	public override void ResetElement()
	{
	}
}
