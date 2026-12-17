using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class TimerBarUI : BaseElement
{
	[Space]
	[SerializeField]
	private RectTransform backgroundRect;

	[SerializeField]
	private RectTransform textRect;

	[SerializeField]
	private RectTransform clockRect;

	[SerializeField]
	[Space]
	private TMP_Text timerText;

	[SerializeField]
	private Image backgroundImage;

	[Space]
	[SerializeField]
	private List<Sprite> backgroundSprites;

	[SerializeField]
	[Space]
	private bool useUpdateSize;

	public void SetText(string text)
	{
	}

	public void SetBackgroundAlpha(float alpha)
	{
	}

	public void SetBackground(ConfigEnums.TimerStyleType styleType)
	{
	}

	public void SetColor(Color color)
	{
	}

	private void UpdateSize()
	{
	}
}
