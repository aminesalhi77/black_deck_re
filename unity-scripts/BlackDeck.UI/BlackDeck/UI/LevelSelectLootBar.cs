using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class LevelSelectLootBar : PoolElement
{
	[SerializeField]
	private RectTransform textBarRect;

	[SerializeField]
	private TMP_Text labelText;

	[SerializeField]
	private RectTransform lootPanel;

	[SerializeField]
	private HorizontalLayoutGroup layoutGroup;

	[SerializeField]
	private float minWidth;

	private readonly List<LevelSelectLoot> _loots;

	public void SetLabel(string text, Color32 color)
	{
	}

	public LevelSelectLoot AddLoot(Action<LevelSelectLoot> onSetup)
	{
		return null;
	}

	public void UpdateSize()
	{
	}

	public void SetMaxSize()
	{
	}

	public override void ResetElement()
	{
	}
}
